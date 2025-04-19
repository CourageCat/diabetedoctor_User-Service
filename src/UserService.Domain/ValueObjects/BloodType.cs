namespace UserService.Domain.ValueObjects;

public record BloodType
{
    public static BloodType APositive => new(BloodTypeEnum.A_Positive);
    public static BloodType ANegative => new(BloodTypeEnum.A_Negative);
    public static BloodType BPositive => new(BloodTypeEnum.B_Positive);
    public static BloodType BNegative => new(BloodTypeEnum.B_Negative);
    public static BloodType ABPositive => new(BloodTypeEnum.AB_Positive);
    public static BloodType ABNegative => new(BloodTypeEnum.AB_Negative);
    public static BloodType OPositive => new(BloodTypeEnum.O_Positive);
    public static BloodType ONegative => new(BloodTypeEnum.O_Negative);

    public BloodTypeEnum Value { get; }

    private BloodType(BloodTypeEnum value)
    {
        Value = value;
    }

    public override string ToString() => Value.ToString();

    public static BloodType Of(BloodTypeEnum bloodTypeEnum)
    {
        return new BloodType(bloodTypeEnum);
    }
}