namespace UserService.Contract.Common.Messages;

public enum UserMessages
{
    [Message("Lịch sử giao dịch của người dùng.", "user_01")]
    GetWalletHistorySuccessfully,
    [Message("Số dư của người dùng.", "user_02")]
    GetWalletBalanceSuccessfully,
    
    [Message("Không tìm thấy người dùng này!", "user_error_01")]
    UserNotFound,
}