using UserService.Contract.Services.Doctor.Commands;
using UserService.Contract.Services.Doctor.Events;
using UserService.Contract.Services.User.Commands;

namespace UserService.Application.UseCases.V1.Commands.Doctor;

public sealed class CreateDoctorCommandHandler
    : ICommandHandler<CreateDoctorCommand>
{
    private readonly ISender _sender;
    private readonly IRepositoryBase<Domain.Models.Hospital, Guid> _hospitalRepository;
    private readonly IRepositoryBase<Domain.Models.Doctor, Guid> _doctorRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly DoctorSettings _doctorSettings;
    private readonly IPublisher _publisher;

    public CreateDoctorCommandHandler
        (IUnitOfWork unitOfWork,
         IRepositoryBase<Domain.Models.Hospital, Guid> hospitalRepository,
         IRepositoryBase<Domain.Models.Doctor, Guid> doctorRepository,
         ISender sender,
         IPublisher publisher,
         IOptions<DoctorSettings> doctorSettings)
    {
        _unitOfWork = unitOfWork;
        _hospitalRepository = hospitalRepository;
        _doctorRepository = doctorRepository;
        _sender = sender;
        _publisher = publisher;
        _doctorSettings = doctorSettings.Value;
    }

    public async Task<Result> Handle
        (CreateDoctorCommand command, CancellationToken cancellationToken)
    {
        // Kiểm tra trước khi tạo tài khoản bác sĩ
        await ValidateBeforeCreateDoctorAsync(command);

        // Gửi qua command user để tạo thông tin về user
        var userId = Guid.NewGuid();
        var user = await _sender.Send(new CreateUserCommand(userId, command.Email, command.FullName, command.Gender), cancellationToken);

        // Tạo thông tin bệnh viện
        var doctorEntity = MapToDoctor(command, (Guid)user.Value.Data.User.Id);

        // Lưu xuống database và gửi sự kiện khi thông tin bác sĩ được tạo thành công
        await SaveAndSendEventToDatabaseAsync(doctorEntity, command);

        return Result.Success(new Success(HospitalMessage.CreateHospitalSuccessfully.GetMessage().Code,
            HospitalMessage.CreateHospitalSuccessfully.GetMessage().Message));
    }

    private async Task ValidateBeforeCreateDoctorAsync(CreateDoctorCommand command)
    {
        // Kiểm tra xem bệnh viện có tồn tại không
        var isHospitalAsync = await _hospitalRepository.AnyAsync(hp => hp.Id == command.HospitalId);

        // Nếu bệnh viện không tìm thấy sẽ báo lỗi
        if (isHospitalAsync == false)
            throw new HospitalException.HospitalNotFoundException();
    }

    private Domain.Models.Doctor MapToDoctor(CreateDoctorCommand command, Guid userId)
    {
        var id = Guid.NewGuid();
        var doctorEntity = Domain.Models.Doctor.Create
            (id: id,
            specialty: command.Specialty,
            yearOfExperience: command.YearOfExperience);

        // Gán Doctor vào User
        doctorEntity.AssignUser(userId);

        // Gán Doctor vào Hospital
        doctorEntity.AssignHospital(command.HospitalId);

        return doctorEntity;
    }

    private async Task<bool> SaveAndSendEventToDatabaseAsync(Domain.Models.Doctor doctorEntity, CreateDoctorCommand command)
    {
        // Lưu xuống database
        _doctorRepository.Add(doctorEntity);
        await _unitOfWork.SaveChangesAsync();

        // Gửi sự kiện đi
        var doctorCreatedEvent = new DoctorCreatedEvent
            (Id: Guid.NewGuid(),
            DoctorName: command.FullName,
            Avatar: "",
            Email: command.Email,
            Password: _doctorSettings.DefaultPassword,
            UserId: doctorEntity.UserId.ToString()
        );

        await _publisher.Publish(doctorCreatedEvent);

        return true;
    }
}
