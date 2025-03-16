using UserService.Contract.DTOs.UserDTOs;

namespace UserService.Contract.Services.User;

public static class Response
{
    public record GetInfoUserResponse(UserDTO User);
}
