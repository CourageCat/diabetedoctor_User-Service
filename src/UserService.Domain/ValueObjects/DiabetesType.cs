namespace UserService.Domain.ValueObjects;

public record DiabetesType
{
    public DiabetesTypeEnum Value { get; }

    private DiabetesType(DiabetesTypeEnum value)
    {
        // Kiểm tra tính hợp lệ nếu cần, chỉ chấp nhận các giá trị từ enum
        if (!Enum.IsDefined(typeof(DiabetesTypeEnum), value))
            throw new ArgumentException("Invalid diabetes type.");

        Value = value;
    }

    public override string ToString() => Value.ToString();

    public static DiabetesType Of(DiabetesTypeEnum value)
    {
        return new DiabetesType(value);
    }
}