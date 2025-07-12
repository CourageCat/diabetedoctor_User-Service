using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class DeleteFilesCommandHandler : ICommandHandler<DeleteFilesCommand, Success>
{
    private readonly IMediaService _mediaService;
    private readonly IRepositoryBase<Domain.Models.Media, Guid> _mediaRepository;

    public DeleteFilesCommandHandler(IMediaService mediaService,
        IRepositoryBase<Domain.Models.Media, Guid> mediaRepository)
    {
        _mediaService = mediaService;
        _mediaRepository = mediaRepository;
    }

    public async Task<Result<Success>> Handle(DeleteFilesCommand request, CancellationToken cancellationToken)
    {
        var imagesFound =
            (await _mediaRepository.FindAllAsync(image => request.ImageIds.Contains(image.Id.ToString()),
                cancellationToken)).ToList();
        if (imagesFound.Count == 0)
        {
            return Result.Failure<Success>(MediaErrors.ImagesNotFoundException);
        }

        var publicIds = imagesFound.Select(x => x.PublicId).ToArray();

        _mediaRepository.RemoveMultiple(imagesFound);
        var resultDeletedImage = await _mediaService.DeleteFilesAsync(publicIds);

        return Result.Success(new Success(MediaMessage.DeleteFilesSuccessfully.GetMessage().Message,
            MediaMessage.DeleteFilesSuccessfully.GetMessage().Code));
    }
}