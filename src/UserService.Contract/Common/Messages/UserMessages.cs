namespace UserService.Contract.Common.Messages;

public enum UserMessages
{
    [Message("Đã lấy thông tin người dùng thành công", "USER_001")]
    GetUserSuccessfully,

    [Message("Tạo thông tin người dùng thành công", "USER_002")]
    CreateUserSuccessfully,

    [Message("Thông tin người dùng không tồn tại", "USER_003")]
    UserNotFoundException,

    [Message("Email này đã tồn tại", "USER_004")]
    EmailExistException,
}
