using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Hospitals.Commands;

namespace UserService.Application.UseCases.V1.Commands.Hospitals;

public sealed class CreateHospitalCommandHandler :ICommandHandler<CreateHospitalCommand, Success>
{
    private readonly IRepositoryBase<HospitalProfile, Guid> _hospitalRepository;
    private readonly IRepositoryBase<AdminProfile, Guid> _adminRepository;
    private readonly IRepositoryBase<Media, Guid> _mediaRepository;

    public CreateHospitalCommandHandler(IRepositoryBase<HospitalProfile, Guid> hospitalRepository, IRepositoryBase<AdminProfile, Guid> adminRepository, IRepositoryBase<Media, Guid> mediaRepository)
    {
        _hospitalRepository = hospitalRepository;
        _adminRepository = adminRepository;
        _mediaRepository = mediaRepository;
    }

    public async Task<Result<Success>> Handle(CreateHospitalCommand request, CancellationToken cancellationToken)
    {
        // Bước 1: Kiểm tra request
        var hospitalEmailFound = await _hospitalRepository.AnyAsync(hospital => hospital.Email == request.Email, cancellationToken);
        if (hospitalEmailFound)
        {
            return Result.Failure<Success>(HospitalErrors.EmailAlreadyExists);
        }
        var phoneNumberFound = await _hospitalRepository.AnyAsync(hospital => hospital.PhoneNumber == request.PhoneNumber, cancellationToken);
        if (phoneNumberFound)
        {
            return Result.Failure<Success>(HospitalErrors.PhoneNumberAlreadyExists);
        }
        var adminFound = await _adminRepository.FindSingleAsync(admin => admin.UserId == request.AdminId, cancellationToken);
        if (adminFound is null)
        {
            return Result.Failure<Success>(AdminErrors.AdminNotFound);
        }
        var hospitalThumbnailFound = await _mediaRepository.FindSingleAsync(media => media.Id == request.Thumbnail,  cancellationToken);
        if (hospitalThumbnailFound is null)
        {
            return Result.Failure<Success>(MediaErrors.ImageNotFound);
        }
        var hospitalImagesFound = (await _mediaRepository.FindAllAsync(media => request.Images.Contains(media.Id), cancellationToken)).ToList();
        if (hospitalImagesFound.Count != request.Images.Count)
        {
            return Result.Failure<Success>(MediaErrors.ImagesNotFound);
        }
        // Bước 2: Tạo HospitalProfile
        var thumbnail = Image.Of(hospitalThumbnailFound.PublicId, hospitalThumbnailFound.PublicUrl);
        hospitalImagesFound.Add(hospitalThumbnailFound);
        var hospitalProfile = CreateHospitalProfileFromCommand(request, adminFound.Id, thumbnail, hospitalImagesFound);
        
        // Bước 4: Lưu xuống Database
        _hospitalRepository.Add(hospitalProfile);
        
        // Cập nhật avatar của hospital thành đã được sử dụng
        hospitalThumbnailFound.Used();
        _mediaRepository.Update(hospitalThumbnailFound);
        
        // Cập nhật images của hospital thành đã được sử dụng
        var hospitalImageIds = hospitalImagesFound.Select(x => x.Id).ToList(); 
        _mediaRepository.UpdateMany(media => hospitalImageIds.Contains(media.Id), setters => setters
            .SetProperty(p => p.IsUsed, true)
            .SetProperty(p => p.ExpiredAt, (DateTime?)null)
            .SetProperty(p => p.ModifiedDate, DateTime.UtcNow));

        // Bước 5: Trả về kết quả thành công
        return Result.Success(new Success(
            HospitalMessages.CreateHospitalSuccessfully.GetMessage().Code,
            HospitalMessages.CreateHospitalSuccessfully.GetMessage().Message));
    }
    
    private HospitalProfile CreateHospitalProfileFromCommand(CreateHospitalCommand command, Guid adminId, Image thumbnail, List<Media> medias)
    {
        var hospitalId = new UuidV7().Value;

        // Tạo HospitalProfile aggregate root
        var doctorProfile = HospitalProfile.Create(
            hospitalId,
            command.Name,
            command.Email,
            command.PhoneNumber,
            command.Website,
            command.Address,
            command.Introduction,
            thumbnail,
            adminId,
            medias
        );

        return doctorProfile;
    }
}