using UserService.Contract.DTOs.MediaDTOs;

namespace UserService.Contract.DTOs.UserDTOs;

public record UserDTO
    (Guid? Id,
    string Email = "",
    string FullName = "",
    string Gender = "",
    string IsActive = "",
    ImageDTO? Avatar = null);

