using UserService.Contract.Common.Messages;

namespace UserService.Contract.Common.DomainErrors;

public static class PackageFeatureErrors
{
    public static readonly Error PackageFeatureValueNotValid = Error.Conflict(PackageFeatureMessages.PackageFeatureValueNotValid.GetMessage().Code,
        PackageFeatureMessages.PackageFeatureValueNotValid.GetMessage().Message);
    public static readonly Error PackageFeatureDuplicated = Error.Conflict(PackageFeatureMessages.PackageFeatureDuplicated.GetMessage().Code,
        PackageFeatureMessages.PackageFeatureDuplicated.GetMessage().Message);
}