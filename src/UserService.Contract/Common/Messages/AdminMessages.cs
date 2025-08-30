namespace UserService.Contract.Common.Messages;

public enum AdminMessages
{
    [Message("Thông tin Dashboard: ", "admin_01")]
    GetDashboardSuccessfully,
    
    [Message("Không tìm thấy Admin này!", "admin_error_01")]
    AdminNotFound,
}