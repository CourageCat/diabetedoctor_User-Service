using Microsoft.AspNetCore.Http;

namespace MediaService.Contract.DTOs.MediaDTOs;

public record UploadImagesRequestDTO
{
    public UploadImagesRequestDTO(IFormFileCollection images)
    {
        Images = images;
    }
    
    public IFormFileCollection Images { get; init; }
}
