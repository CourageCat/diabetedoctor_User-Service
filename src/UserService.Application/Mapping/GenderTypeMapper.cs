namespace UserService.Application.Mapping;

public static class GenderTypeMapper
{
    public static GenderDto ToDto(GenderEnum GenderEnum)
    {
        return GenderEnum switch
        {
            GenderEnum.Male => GenderDto.Male,
            GenderEnum.Female => GenderDto.Female,
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public static GenderEnum ToDomain(GenderDto GenderDto)
    {
        return GenderDto switch
        {
            GenderDto.Male => GenderEnum.Male,
            GenderDto.Female => GenderEnum.Female,
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}