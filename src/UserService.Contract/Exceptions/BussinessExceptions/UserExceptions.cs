using UserService.Contract.Common.Messages;

namespace UserService.Contract.Exceptions.BussinessExceptions;

public static class UserExceptions
{
    public sealed class UserNotFoundException : NotFoundException
    {
        public UserNotFoundException()
                : base(UserMessages.UserNotFoundException.GetMessage().Message,
                    UserMessages.UserNotFoundException.GetMessage().Code)
        { }
    }
}
