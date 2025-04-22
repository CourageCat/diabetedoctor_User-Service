namespace UserService.Application.Mapping;

public static class GenderTypeMapper
{
    public static GenderDto ToDto(GenderEnum genderEnum)
    {
        return genderEnum switch
        {
            GenderEnum.Male => GenderDto.Male,
            GenderEnum.Female => GenderDto.Female,
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public static GenderEnum ToDomain(GenderDto genderDto)
    {
        return genderDto switch
        {
            GenderDto.Male => GenderEnum.Male,
            GenderDto.Female => GenderEnum.Female,
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}