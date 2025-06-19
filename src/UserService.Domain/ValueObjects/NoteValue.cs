using System.Text.Json.Serialization;

namespace UserService.Domain.ValueObjects;

/// <summary>
/// Giá trị sức khỏe dạng ghi chú (note), dùng để mô tả bằng chữ.
/// </summary>
public sealed class NoteValue : HealthRecordValue
{
    public string Type => "note";
    public string Description { get; } // Mô tả
    public string? Note { get; }

    [JsonConstructor]
    public NoteValue(string description, string? note = null)
    {
        Description = description;
        Note = note;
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
