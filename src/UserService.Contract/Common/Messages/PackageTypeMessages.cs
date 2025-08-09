namespace UserService.Contract.Common.Messages;

public enum PackageTypeMessages
{
    [Message("Danh sách loại gói dịch vụ: ", "package_type_01")]
    GetAllPackageTypesSuccessfully,
    
    [Message("Không tìm thấy loại gói dịch vụ này!", "package_error_01")]
    PackageTypeNotFound,
}