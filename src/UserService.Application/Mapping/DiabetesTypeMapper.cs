namespace UserService.Application.Mapping;

public static class DiabetesTypeMapper
{
    public static DiabetesTypeDto ToDto(DiabetesTypeEnum diabetesTypeEnum)
    {
        return diabetesTypeEnum switch
        {
            DiabetesTypeEnum.Type1 => DiabetesTypeDto.Type1,
            DiabetesTypeEnum.Type2 => DiabetesTypeDto.Type2,
            DiabetesTypeEnum.Gestational => DiabetesTypeDto.Gestational,
            DiabetesTypeEnum.Other => DiabetesTypeDto.Other,
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public static DiabetesTypeEnum ToDomain(DiabetesTypeDto diabetesTypeDto)
    {
        return diabetesTypeDto switch
        {
            DiabetesTypeDto.Type1 => DiabetesTypeEnum.Type1,
            DiabetesTypeDto.Type2 => DiabetesTypeEnum.Type2,
            DiabetesTypeDto.Gestational => DiabetesTypeEnum.Gestational,
            DiabetesTypeDto.Other => DiabetesTypeEnum.Other,
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}