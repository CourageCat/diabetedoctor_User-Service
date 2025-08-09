namespace UserService.Contract.Common.Messages;

public enum PackageFeatureMessages
{
    [Message("Tạo tính năng gói dịch vụ thành công.", "package_feature_01")]
    CreatePackageFeatureSuccessfully,
    
    [Message("Giá trị của tính năng không phù hợp", "package_feature_error_01")]
    PackageFeatureValueNotValid,
    [Message("Không được thêm trùng tính năng!", "package_feature_error_02")]
    PackageFeatureDuplicated,
}