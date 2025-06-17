namespace UserService.Domain.ValueObjects;

/// <summary>
/// Giá trị sức khỏe dạng ghi chú (note), dùng để mô tả bằng chữ.
/// </summary>
public sealed class NoteValue : HealthRecordValue
{
    public string Description { get; } // Mô tả

    private NoteValue() { }

    private NoteValue(string description)
    {
        Description = description;
    }

    public static NoteValue Of(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Ghi chú không được để trống.");

        return new NoteValue(description.Trim());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Description;
    }
}
