namespace UserService.Contract.Common.Messages;

public enum PackageTypeMessages
{
    [Message("Danh sách loại gói dịch vụ: ", "package_type_01")]
    GetAllPackageTypesSuccessfully,
    [Message("Tạo loại gói dịch vụ thành công", "package_type_02")]
    CreatePackageTypeSuccessfully,
    
    [Message("Không tìm thấy loại gói dịch vụ này!", "package_error_01")]
    PackageTypeNotFound,
    [Message("Tên loại gói dịch vụ đã bị trùng!", "package_error_02")]
    PackageTypeNameDuplicated,
}