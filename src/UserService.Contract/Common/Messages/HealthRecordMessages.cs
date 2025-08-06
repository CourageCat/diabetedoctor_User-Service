namespace UserService.Contract.Common.Messages;

public enum HealthRecordMessages
{
    [Message("Tạo chỉ số sức khỏe thành công.", "care_plan_template_01")]
    CreateHealthRecordSuccessfully,
    [Message("Tạo ghi chú từ AI thành công.", "care_plan_template_01")]
    UpdateAiNoteSuccessfully,
    
    [Message("Không tìm thấy chỉ số sức khỏe này!", "care_plan_template_error_01")]
    HealthRecordNotFound,
    [Message("Chỉ số sức khỏe không phải của người dùng này!", "care_plan_template_error_02")]
    HealthRecordNotBelongToUser,
    [Message("Cập nhật ghi chú từ AI thất bại!", "care_plan_template_error_03")]
    GenerateAiNoteFailed,
}