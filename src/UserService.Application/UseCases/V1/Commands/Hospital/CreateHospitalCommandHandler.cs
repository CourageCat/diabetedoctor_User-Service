using UserService.Contract.Services.Hospital.Commands;
using UserService.Contract.Services.Hospital.Events;
using UserService.Contract.Services.User.Commands;

namespace UserService.Application.UseCases.V1.Commands.Hospital;

public sealed class CreateHospitalCommandHandler
    : ICommandHandler<CreateHospitalCommand>
{
    private readonly ISender _sender;
    private readonly IRepositoryBase<Domain.Models.Hospital, Guid> _hospitalRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly HospitalSettings _hospitalSetting;
    private readonly IPublisher _publisher;

    public CreateHospitalCommandHandler
        (IUnitOfWork unitOfWork,
         IRepositoryBase<Domain.Models.Hospital, Guid> hospitalRepository,
         ISender sender,
         IPublisher publisher,
         IOptions<HospitalSettings> hospitalSetting)
    {
        _unitOfWork = unitOfWork;
        _hospitalRepository = hospitalRepository;
        _sender = sender;
        _publisher = publisher;
        _hospitalSetting = hospitalSetting.Value;
    }

    public async Task<Result> Handle
        (CreateHospitalCommand command, CancellationToken cancellationToken)
    {
        // Kiểm tra trước khi tạo tài khoản bệnh viện
        await ValidateBeforeCreateHospitalAsync(command);

        // Gửi qua command user để tạo thông tin về user
        var userId = Guid.NewGuid();
        var user = await _sender.Send(new CreateUserCommand(userId, command.Email, command.Name, Contract.Common.Enums.GenderType.Male), cancellationToken);

        // Tạo thông tin bệnh viện
        var hospitalEntity = MapToHospital(command, (Guid)user.Value.Data.User.Id);

        // Lưu xuống database và gửi sự kiện khi thông tin bệnh viện được tạo thành công
        await SaveAndSendEventToDatabaseAsync(hospitalEntity);

        return Result.Success(new Success(HospitalMessage.CreateHospitalSuccessfully.GetMessage().Code,
            HospitalMessage.CreateHospitalSuccessfully.GetMessage().Message));
    }

    private async Task ValidateBeforeCreateHospitalAsync(CreateHospitalCommand command)
    {
        // Kiểm tra xem tên bệnh viện có bị trùng không
        var isValidate = await _hospitalRepository
            .AnyAsync(hp => hp.Name == command.Name);

        // Nếu tên bệnh viên trùng sẽ trả về lỗi
        if (isValidate == true)
            throw new HospitalException.HospitalNameExistException();
    }

    private Domain.Models.Hospital MapToHospital(CreateHospitalCommand command, Guid userId)
    {
        var id = Guid.NewGuid();
        var hospitalEntity = Domain.Models.Hospital
            .Create(id: id,
            name: command.Name,
            email: command.Email,
            address: command.Address,
            description: command.Description,
            contactNumber: command.ContactNumber,
            establishedDate: command.EstablishedDate.ToUniversalTime());

        // Gán hospital vào user
        hospitalEntity.AssignUser(userId);

        return hospitalEntity;
    }

    private async Task<bool> SaveAndSendEventToDatabaseAsync(Domain.Models.Hospital hospitalEntity)
    {
        // Lưu xuống database
        _hospitalRepository.Add(hospitalEntity);
        await _unitOfWork.SaveChangesAsync();

        // Gửi sự kiện đi
        var hospitalCreatedEvent = new HospitalCreatedEvent
            (Id: Guid.NewGuid(),
            HospitalName: hospitalEntity.Name,
            Avatar: "",
            Email: hospitalEntity.Email,
            Password: _hospitalSetting.DefaultPassword,
            UserId: hospitalEntity.UserId.ToString()
        );
        
        await _publisher.Publish(hospitalCreatedEvent);

        return true;
    }
}
