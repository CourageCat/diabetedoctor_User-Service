using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Patients.Commands;
using MediaType = UserService.Contract.Enums.MediaType;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class ChangeAvatarCommandHandler : ICommandHandler<ChangeAvatarCommand, Success>
{
    private readonly IMediaService _mediaService;
    private readonly IRepositoryBase<UserInfo, Guid>  _userRepository;
    private readonly IRepositoryBase<Media, Guid> _mediaRepository;

    public ChangeAvatarCommandHandler(IMediaService mediaService, IRepositoryBase<UserInfo, Guid> userRepository, IRepositoryBase<Media, Guid> mediaRepository)
    {
        _mediaService = mediaService;
        _userRepository = userRepository;
        _mediaRepository = mediaRepository;
    }

    public async Task<Result<Success>> Handle(ChangeAvatarCommand command, CancellationToken cancellationToken)
    {
        var userFound = await _userRepository.FindSingleAsync(user => user.Id == command.UserId, cancellationToken);
        if (userFound is null)
        {
            return FailureFromMessage(PatientErrors.ProfileNotExist);
        }
        var imageUploaded = await _mediaService.UploadFileAsync(command.Avatar, MediaType.Image);
        if (imageUploaded.Error != null)
        {
            return FailureFromMessage(PatientErrors.ChangeAvatarFailed);
        }

        // Only delete directly image if user has updated avatar for the first time
        if (!userFound.IsFirstUpdatedAvatar)
        {
            var oldAvatar = await _mediaRepository.FindSingleAsync(media => media.UserInfoId == userFound.Id, cancellationToken);
            _mediaRepository.Remove(oldAvatar!);
        }

        var imageId = Guid.NewGuid();
        var imageUpdated = Domain.Models.Media.Create(imageId, imageUploaded.PublicId,
            imageUploaded.SecureUrl.AbsoluteUri, Domain.Enums.MediaType.Image, command.UserId, command.UserId);
        userFound.UpdateAvatar(imageUpdated); 
        _userRepository.Update(userFound);
        _mediaRepository.Add(imageUpdated);
        return Result.Success(new Success(PatientMessages.ChangeAvatarSuccessfully.GetMessage().Code, PatientMessages.ChangeAvatarSuccessfully.GetMessage().Message));
    }
    
    private static Result<Success> FailureFromMessage(Error error)
    {
        return Result.Failure<Success>(error);
    }
}