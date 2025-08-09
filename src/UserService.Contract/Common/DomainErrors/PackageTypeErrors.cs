using UserService.Contract.Common.Messages;

namespace UserService.Contract.Common.DomainErrors;

public static class PackageTypeErrors
{
    public static readonly Error PackageTypeNotFound = Error.NotFound(PackageTypeMessages.PackageTypeNotFound.GetMessage().Code,
        PackageTypeMessages.PackageTypeNotFound.GetMessage().Message);
}