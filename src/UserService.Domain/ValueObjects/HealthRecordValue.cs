namespace UserService.Domain.ValueObjects;

/// <summary>
/// Lớp trừu tượng đại diện cho giá trị của một bản ghi sức khỏe.
/// Dùng trong các bản ghi như đường huyết, huyết áp, chỉ số cơ thể,...
/// </summary>
/// <remarks>
/// Các lớp kế thừa bao gồm:
/// <list type="bullet">
///     <item><description><see cref="SingleValue"/> – cho các chỉ số đơn lẻ như đường huyết.</description></item>
///     <item><description><see cref="BloodPressureValue"/> – cho ghi chú về huyết áp.</description></item>
///     <item><description><see cref="NoteValue"/> – cho ghi chú dạng chữ.</description></item>
/// </list>
/// </remarks>
public abstract class HealthRecordValue : ValueObject
{
}
