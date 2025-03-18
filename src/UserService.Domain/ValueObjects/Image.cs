namespace UserService.Domain.ValueObjects;

public record Image
{
    public Image(string publicUrl)
    {
        PublicUrl = publicUrl;
    }

    public string PublicUrl { get; }

    public static Image Of(string publicUrl)
    {
        return new Image(publicUrl);
    }
}