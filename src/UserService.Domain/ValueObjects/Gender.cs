namespace UserService.Domain.ValueObjects;

public record Gender
{
    public static Gender Male => new(GenderEnum.Male);
    public static Gender Female => new(GenderEnum.Female);

    public GenderEnum Value { get; }

    private Gender(GenderEnum value)
    {
        Value = value;
    }
    public override string ToString() => Value.ToString();

    public static Gender Of(GenderEnum gender)
    {
        return new Gender(gender);
    }
}