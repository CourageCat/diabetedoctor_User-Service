namespace UserService.Contract.Common.Messages;

public enum ServicePackageMessages
{
    [Message("Tạo gói dịch vụ thành công.", "service_package_01")]
    CreateServicePackageSuccessfully,
    [Message("Danh sách gói dịch vụ.", "service_package_02")]
    GetAllServicePackagesSuccessfully,
    
    [Message("Không tìm thấy gói dịch vụ!", "package_feature_error_01")]
    ServicePackageNotFound,
}