
namespace UserService.Application.Mapping;

public static class BloodTypeMapper
{
    public static BloodTypeDto ToDto(BloodTypeEnum bloodTypeEnum)
    {
        return bloodTypeEnum switch
        {
            BloodTypeEnum.A_Positive => BloodTypeDto.A_Positive,
            BloodTypeEnum.A_Negative => BloodTypeDto.A_Negative,
            BloodTypeEnum.B_Positive => BloodTypeDto.B_Positive,
            BloodTypeEnum.B_Negative => BloodTypeDto.B_Negative,
            BloodTypeEnum.AB_Positive => BloodTypeDto.AB_Positive,
            BloodTypeEnum.AB_Negative => BloodTypeDto.AB_Negative,
            BloodTypeEnum.O_Positive => BloodTypeDto.O_Positive,
            BloodTypeEnum.O_Negative => BloodTypeDto.O_Negative,
            _ => throw new ArgumentOutOfRangeException(nameof(bloodTypeEnum), bloodTypeEnum, null)
        };
    }

    public static BloodTypeEnum ToDomain(BloodTypeDto bloodTypeDto)
    {
        return bloodTypeDto switch
        {
            BloodTypeDto.A_Positive => BloodTypeEnum.A_Positive,
            BloodTypeDto.A_Negative => BloodTypeEnum.A_Negative,
            BloodTypeDto.B_Positive => BloodTypeEnum.B_Positive,
            BloodTypeDto.B_Negative => BloodTypeEnum.B_Negative,
            BloodTypeDto.AB_Positive => BloodTypeEnum.AB_Positive,
            BloodTypeDto.AB_Negative => BloodTypeEnum.AB_Negative,
            BloodTypeDto.O_Positive => BloodTypeEnum.O_Positive,
            BloodTypeDto.O_Negative => BloodTypeEnum.O_Negative,
            _ => throw new ArgumentOutOfRangeException(nameof(bloodTypeDto), bloodTypeDto, null)
        };
    }
}
