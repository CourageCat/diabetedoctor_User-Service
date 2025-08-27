using UserService.Contract.Common.Messages;

namespace UserService.Contract.Common.DomainErrors;

public static class UserErrors
{
    public static readonly Error UserNotFound = Error.NotFound(UserMessages.UserNotFound.GetMessage().Code,
        UserMessages.UserNotFound.GetMessage().Message);
}