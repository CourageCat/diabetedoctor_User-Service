namespace UserService.Application.Mapping;

public static class Mapper
{
    /// <summary>
    /// Map DTO sang ValueObject FullName
    /// </summary>
    public static FullName MapFullName(FullNameDto dto)
    {
        return dto.ToDomain();
    }
    
    /// <summary>
    /// Map ValueObject sang DTO FullNameDto
    /// </summary>
    public static FullNameDto MapFullNameDto(FullName fullName)
    {
        return fullName.ToDto();
    }
}