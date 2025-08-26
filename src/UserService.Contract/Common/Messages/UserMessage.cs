namespace UserService.Contract.Common.Messages;

public enum UserMessages
{
    [Message("Lịch sử giao dịch của người dùng.", "user_01")]
    GetWalletHistorySuccessfully,
}