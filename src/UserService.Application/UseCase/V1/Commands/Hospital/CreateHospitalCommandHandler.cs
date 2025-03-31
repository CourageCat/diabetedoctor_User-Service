using UserService.Contract.Services.Hospital;
using UserService.Contract.Services.User;

namespace UserService.Application.UseCase.V1.Commands.Hospital;

public sealed class CreateHospitalCommandHandler
    (IUnitOfWork unitOfWork, ISender sender, IPublisher publisher, IOptions<HospitalSetting> hospitalSetting)
    : ICommandHandler<CreateHospitalCommand>
{
    public async Task<Result> Handle(CreateHospitalCommand command, CancellationToken cancellationToken)
    {
        // Kiểm tra trước khi tạo tài khoản bệnh viện
        await ValidateBeforeCreateHospital(command);

        // Gửi qua command user để tạo thông tin về user
        var user = await sender.Send(new CreateUserCommand(command.Email, command.Name, "Male"), cancellationToken);

        // Tạo thông tin bệnh viện
        var hospitalEntity = MapToHospital(command, (Guid)user.Value.Data.User.Id);

        // Lưu xuống database và gửi sự kiện khi thông tin bệnh viện được tạo thành công
        await SaveAndSendEventToDatabase(hospitalEntity);

        return Result.Success(new Success(HospitalMessage.CreateHospitalSuccessfully.GetMessage().Code,
            HospitalMessage.CreateHospitalSuccessfully.GetMessage().Message));
    }

    private async Task ValidateBeforeCreateHospital(CreateHospitalCommand command)
    {
        // Kiểm tra xem tên bệnh viện có bị trùng không
        var isValidate = await unitOfWork.HospitalRepository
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

    private async Task<bool> SaveAndSendEventToDatabase(Domain.Models.Hospital hospitalEntity)
    {
        // Lưu xuống database
        unitOfWork.HospitalRepository.Add(hospitalEntity);
        await unitOfWork.SaveChangesAsync();

        // Gửi sự kiện đi
        var hospitalCreatedEvent = new HospitalCreatedEvent
            (Id: Guid.NewGuid(),
            HospitalName: hospitalEntity.Name,
            Avatar: "",
            Email: hospitalEntity.Email,
            Password: hospitalSetting.Value.DefaultPassword,
            UserId: hospitalEntity.UserId.ToString()
        );

        await publisher.Publish(hospitalCreatedEvent);
        
        return true;
    }
}
