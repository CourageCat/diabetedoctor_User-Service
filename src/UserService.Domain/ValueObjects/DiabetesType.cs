namespace UserService.Domain.ValueObjects;

public record DiabetesType
{
    public DiabetesTypeEnum Type { get; }

    private DiabetesType(DiabetesTypeEnum type)
    {
        // Kiểm tra tính hợp lệ nếu cần, chỉ chấp nhận các giá trị từ enum
        if (!Enum.IsDefined(typeof(DiabetesTypeEnum), type))
            throw new ArgumentException("Invalid diabetes type.");

        Type = type;
    }

    public override string ToString() => Type.ToString();

    public static DiabetesType Of(DiabetesTypeEnum type)
    {
        return new DiabetesType(type);
    }
}