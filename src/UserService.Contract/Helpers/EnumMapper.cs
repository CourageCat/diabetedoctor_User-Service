namespace UserService.Contract.Helpers;

public static class EnumMapper
{
    /// <summary>
    /// Map tự động giữa 2 enum cùng tên value.
    /// </summary>
    public static TTarget ToEnum<TSource, TTarget>(this TSource source)
        where TSource : Enum
        where TTarget : Enum
    {
        var sourceName = source.ToString();

        if (Enum.TryParse(typeof(TTarget), sourceName, out var result))
            return (TTarget)result!;

        throw new ArgumentException($"Không thể map enum {typeof(TSource).Name}.{sourceName} sang {typeof(TTarget).Name}");
    }
}