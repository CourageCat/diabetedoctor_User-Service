namespace UserService.Contract.Common.Messages;

public enum HealthRecordMessages
{
    [Message("Tạo chỉ số sức khỏe thành công.", "care_plan_template_01")]
    CreateHealthRecordSuccessfully,
    [Message("Tạo chỉ số sức khỏe thành công.", "care_plan_template_error_01")]
    HealthRecordNotFound,
}