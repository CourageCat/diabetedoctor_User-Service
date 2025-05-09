using UserService.Contract.Services.Hospital.Commands;
using UserService.Contract.Services.Hospital.Events;
using UserService.Contract.Services.User.Events;

namespace UserService.Application.UseCases.V1.Commands.Hospital;


public sealed class CreateHospitalCommandHandler : ICommandHandler<CreateHospitalCommand>
{
    private readonly IPublisher _publisher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly HospitalSettings _hospitalSetting;
    private readonly IRepositoryBase<Domain.Models.Hospital, Guid> _hospitalRepo;
    private readonly IRepositoryBase<Domain.Models.User, Guid> _userRepo;

    public CreateHospitalCommandHandler(
        IUnitOfWork unitOfWork,
        IRepositoryBase<Domain.Models.Hospital, Guid> hospitalRepo,
        IPublisher publisher,
        IOptions<HospitalSettings> hospitalSetting,
        IRepositoryBase<Domain.Models.User, Guid> userRepo)
    {
        _unitOfWork = unitOfWork;
        _hospitalRepo = hospitalRepo;
        _publisher = publisher;
        _hospitalSetting = hospitalSetting.Value;
        _userRepo = userRepo;
    }

    public async Task<Result> Handle(CreateHospitalCommand command, CancellationToken cancellationToken)
    {
        await EnsureHospitalNameOrEmailUniqueAsync(command.Name, command.Email);

        var hospital = CreateHospitalEntity(command);
        var user = CreateUserEntity(command, hospital);
        
        _hospitalRepo.Add(hospital);
        _userRepo.Add(user);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Gửi event hospitalStaffCreatedEvent
        var hospitalStaffCreatedEvent = new HospitalStaffCreatedEvent
            (Guid.NewGuid(), hospital.Name, user.Avatar.PublicUrl, user.Email, _hospitalSetting.DefaultPassword, user.Id.ToString());

        var userCreatedEvent = new UserCreatedEvent(Guid.NewGuid(), user.FullName, user.Avatar.PublicUrl, user.Id);

        await Task.WhenAll(
            _publisher.Publish(hospitalStaffCreatedEvent, cancellationToken),
            _publisher.Publish(userCreatedEvent, cancellationToken)
        );

        return Result.Success(new Success(
            HospitalMessages.CreateHospitalSuccessfully.GetMessage().Code,
            HospitalMessages.CreateHospitalSuccessfully.GetMessage().Message));
    }

    private async Task EnsureHospitalNameOrEmailUniqueAsync(string name, string email)
    {
        // Kiểm tra xem đã tồn tại bệnh viện nào có tên hoặc email trùng chưa
        var existing = await _hospitalRepo
        .FindSingleAsync(h => h.Name == name || h.Email == email);

        if (existing == null) return;

        if (existing.Name == name)
            throw new HospitalExceptions.HospitalNameExistException();

        throw new UserExceptions.EmailExistException();
    }

    private Domain.Models.Hospital CreateHospitalEntity(CreateHospitalCommand command)
    {
        var hospitalId = Guid.NewGuid();

        // Tạo thông tin bệnh viện
        var hospital = Domain.Models.Hospital.Create(
            id: hospitalId,
            name: command.Name,
            email: command.Email,
            address: command.Address,
            description: command.Description,
            contactNumber: command.ContactNumber,
            establishedDate: command.EstablishedDate.ToUniversalTime());
        
        return hospital;
    }

    private Domain.Models.User CreateUserEntity(CreateHospitalCommand command, Domain.Models.Hospital hospital)
    {
        // Tạo tài khoản admin nhân viên y tế
        var avatar = Image.Of(_hospitalSetting.DefaultAvatar);
        var user = Domain.Models.User.Create(command.Name, avatar, email: command.Email);
        var hospitalStaffAdmin = Domain.Models.HospitalStaff.Create(DateTime.UtcNow, Gender.Male, HospitalRole.Admin);

        hospital.AddStaff(hospitalStaffAdmin);
        user.AssignToHospitalStaff(hospitalStaffAdmin);

        return user;
    }
}