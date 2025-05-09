using UserService.Contract.Services.Hospital.Commands;
using UserService.Contract.Services.Hospital.Events;
using UserService.Contract.Services.User.Events;

namespace UserService.Application.UseCases.V1.Commands.Hospital;

public sealed class CreateHospitalStaffCommandHandler : ICommandHandler<CreateHospitalStaffCommand>
{
    private readonly IRepositoryBase<Domain.Models.Hospital, Guid> _hospitalRepository;
    private readonly IRepositoryBase<Domain.Models.User, Guid> _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly HospitalStaffSettings _doctorSettings;
    private readonly UserSettings _userSettings;
    private readonly IPublisher _publisher;

    public CreateHospitalStaffCommandHandler(
        IOptions<HospitalStaffSettings> doctorSettings,
        IOptions<UserSettings> userSettings,
        IUnitOfWork unitOfWork,
        IRepositoryBase<Domain.Models.Hospital, Guid> hospitalRepository,
        IRepositoryBase<Domain.Models.User, Guid> userRepository,
        IPublisher publisher)
    {
        _doctorSettings = doctorSettings.Value;
        _userSettings = userSettings.Value;
        _unitOfWork = unitOfWork;
        _hospitalRepository = hospitalRepository;
        _userRepository = userRepository;
        _publisher = publisher;
    }

    public async Task<Result> Handle(CreateHospitalStaffCommand command, CancellationToken cancellationToken)
    {
        await EnsureEmailUniqueAsync(command.Email);

        var hospital = await GetHospitalOrThrowAsync((Guid)command.HospitalId);

        var user = CreateHospitalStaffUser(command, hospital);

        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Gửi sự kiện đi
        var hospitalStaffCreatedEvent = new HospitalStaffCreatedEvent
           (Guid.NewGuid(), user.FullName, user.Avatar.PublicUrl, user.Email, _doctorSettings.DefaultPassword, user.Id.ToString());

        var userCreatedEvent = new UserCreatedEvent(Guid.NewGuid(), user.FullName, user.Avatar.PublicUrl, user.Id);

        await Task.WhenAll(
            _publisher.Publish(hospitalStaffCreatedEvent, cancellationToken),
            _publisher.Publish(userCreatedEvent, cancellationToken)
        );

        return Result.Success(new Success(HospitalMessages.HospitalStaffCreateSuccessfully.GetMessage().Code,
           HospitalMessages.HospitalStaffCreateSuccessfully.GetMessage().Message));
    }

    private async Task EnsureEmailUniqueAsync(string email)
    {
        var exists = await _userRepository.AnyAsync(u => u.Email == email);
        if (exists)
            throw new UserExceptions.EmailExistException();
    }

    private async Task<Domain.Models.Hospital> GetHospitalOrThrowAsync(Guid hospitalId)
    {
        var hospital = await _hospitalRepository.FindSingleAsync(h => h.Id == hospitalId);
        if (hospital == null)
            throw new HospitalExceptions.HospitalNotFoundException();

        return hospital;
    }

    private Domain.Models.User CreateHospitalStaffUser(CreateHospitalStaffCommand command, Domain.Models.Hospital hospital)
    {
        var gender = ValueObjectMapper.MapGender(command.Gender);
        var hospitalRole = ValueObjectMapper.MapHospitalRoleType(command.HospitalRole);
        var avatar = Image.Of(_userSettings.AvatarDefaultUrl);

        var user = Domain.Models.User.Create(command.FullName, avatar, email: command.Email, id: new UuidV7().Value);
        var hospitalStaff = Domain.Models.HospitalStaff.Create(command.DateOfBirth, gender, hospitalRole);

        hospital.AddStaff(hospitalStaff);
        user.AssignToHospitalStaff(hospitalStaff);

        return user;
    }
}
