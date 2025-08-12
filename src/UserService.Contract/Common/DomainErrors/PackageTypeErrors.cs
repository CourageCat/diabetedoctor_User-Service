using UserService.Contract.Common.Messages;

namespace UserService.Contract.Common.DomainErrors;

public static class PackageTypeErrors
{
    public static readonly Error PackageTypeNotFound = Error.NotFound(PackageTypeMessages.PackageTypeNotFound.GetMessage().Code,
        PackageTypeMessages.PackageTypeNotFound.GetMessage().Message);
    public static readonly Error PackageTypeNameDuplicated = Error.Conflict(PackageTypeMessages.PackageTypeNameDuplicated.GetMessage().Code,
        PackageTypeMessages.PackageTypeNameDuplicated.GetMessage().Message);
}