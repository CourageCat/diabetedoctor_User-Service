using Microsoft.Extensions.Options;
using UserService.Contract.Common.Constants;
using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Doctors.Commands;
using UserService.Contract.Services.Patients.Commands;
using UserService.Contract.Settings;
using DiagnosisInfo = UserService.Domain.ValueObjects.DiagnosisInfo;

namespace UserService.Application.UseCases.V1.Commands.Doctors;

/// <summary>
/// Xử lý việc tạo hồ sơ bệnh nhân từ lệnh đầu vào, bao gồm tạo thông tin bệnh nhân, tình trạng tiểu đường,
/// tiền sử bệnh nền, ghi chú sức khỏe và lưu trữ vào cơ sở dữ liệu.
/// </summary>
public sealed class CreateDoctorCommandHandler : ICommandHandler<CreateDoctorCommand, Success>
{
    private readonly IRepositoryBase<HospitalStaff, Guid> _hospitalStaffRepository;
    private readonly IRepositoryBase<DoctorProfile, Guid> _doctorProfileRepo;
    private readonly IRepositoryBase<UserInfo, Guid> _userInfoRepo;
    private readonly IRepositoryBase<Media, Guid> _mediaRepository;

    public CreateDoctorCommandHandler(IRepositoryBase<HospitalStaff, Guid> hospitalStaffRepository,
        IRepositoryBase<DoctorProfile, Guid> doctorProfileRepo, IRepositoryBase<UserInfo, Guid> userInfoRepo,
        IRepositoryBase<Media, Guid> mediaRepository)
    {
        _hospitalStaffRepository = hospitalStaffRepository;
        _doctorProfileRepo = doctorProfileRepo;
        _userInfoRepo = userInfoRepo;
        _mediaRepository = mediaRepository;
    }

    public async Task<Result<Success>> Handle(CreateDoctorCommand command, CancellationToken cancellationToken)
    {
        // Bước 1: Kiểm tra request
        var hospitalStaffFound =
            await _hospitalStaffRepository.FindSingleAsync(staff => staff.UserId == command.HospitalStaffId,
                cancellationToken);
        if (hospitalStaffFound is null)
        {
            return FailureFromMessage(HospitalStaffErrors.HospitalStaffNotFoundException);
        }

        var doctorAvatarFound =
            await _mediaRepository.FindSingleAsync(image => image.Id == command.Avatar, cancellationToken);
        if (doctorAvatarFound is null)
        {
            return FailureFromMessage(MediaErrors.ImageNotFoundException);
        }

        var doctorImagesFound =
            (await _mediaRepository.FindAllAsync(image => command.Images.Contains(image.Id), cancellationToken))
            .ToList();
        if (doctorImagesFound.Count != command.Images.ToList().Count)
        {
            return FailureFromMessage(MediaErrors.ImagesNotFoundException);
        }

        var doctorImagesIds = doctorImagesFound.Select(x => x.Id).ToList();
        // Bước 2: Tạo UserInfo
        var avatar = Image.Of(doctorAvatarFound.PublicId, doctorAvatarFound.PublicUrl);
        var userInfo = CreateUserInfoFromCommand(command, command.PhoneNumber, avatar);
        _userInfoRepo.Add(userInfo);

        // Bước 3: Tạo DoctorProfile
        doctorImagesFound.Add(doctorAvatarFound);
        var doctorProfile = CreateDoctorProfileFromCommand(command, hospitalStaffFound.Id, hospitalStaffFound.HospitalProfileId, userInfo.Id,
            doctorImagesFound);

        // Bước 4: Lưu xuống Database
        _doctorProfileRepo.Add(doctorProfile);
        // Cập nhật các hình của doctor thành đã được sử dụng
        doctorImagesIds.Add(doctorAvatarFound.Id);
        _mediaRepository.UpdateMany(media => doctorImagesIds.Contains(media.Id), setters => setters
            .SetProperty(p => p.IsUsed, true)
            .SetProperty(p => p.ExpiredAt, (DateTime?)null)
            .SetProperty(p => p.ModifiedDate, DateTime.UtcNow));

        // Bước 5: Trả về kết quả thành công
        return Result.Success(new Success(
            PatientMessages.CreateProfileSuccessfully.GetMessage().Code,
            PatientMessages.CreateProfileSuccessfully.GetMessage().Message));
    }

    private UserInfo CreateUserInfoFromCommand(CreateDoctorCommand command, string phoneNumber, Image avatar)
    {
        var userId = new UuidV7().Value;
        var dateOfBirth = DateTime.SpecifyKind(command.DateOfBirth, DateTimeKind.Utc);
        // Chuyển đổi các enum từ command sang domain enum
        var gender = command.Gender.ToEnum<GenderEnum, GenderType>();
        var fullName = FullName.Create(command.LastName, command.MiddleName, command.FirstName);
        return UserInfo.Create(userId, null, phoneNumber, avatar, fullName, dateOfBirth, gender, RoleType.Doctor);
    }

    /// <summary>
    /// Tạo patientProfile
    /// </summary>
    private DoctorProfile CreateDoctorProfileFromCommand(CreateDoctorCommand command, Guid hospitalStaffId, Guid hospitalId, Guid userId,
        IEnumerable<Media> images)
    {
        // Chuyển đổi các enum từ command sang domain enum
        var position = command.Position.ToEnum<DoctorPositionEnum, DoctorPositionType>();

        var doctorId = new UuidV7().Value;

        // Tạo DoctorProfile aggregate root
        var doctorProfile = DoctorProfile.Create(
            doctorId,
            userId,
            hospitalId,
            hospitalStaffId,
            command.NumberOfExperiences,
            position,
            command.Introduction,
            images
        );

        return doctorProfile;
    }

    private static Result<Success> FailureFromMessage(Error error)
    {
        return Result.Failure<Success>(error);
    }
}