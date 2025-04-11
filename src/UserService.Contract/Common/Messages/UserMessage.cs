namespace UserService.Contract.Common.Messages;

public enum UserMessage
{
    [Message("Đã lấy thông tin người dùng thành công", "USERL_001")]
    GetUserSuccessfully,

    [Message("Tạo thông tin người dùng thành công", "USERL_002")]
    CreateUserSuccessfully,

    [Message("Không tìm thấy thông tin người dùng", "USERL_003")]
    UserNotFoundException,
}
