using System.ComponentModel.DataAnnotations;

namespace UserService.Domain.Enums;

public enum BloodTypeEnum
{
    [Display(Name = "A+")]
    A_Positive,

    [Display(Name = "A−")]
    A_Negative,

    [Display(Name = "B+")]
    B_Positive,

    [Display(Name = "B−")]
    B_Negative,

    [Display(Name = "AB+")]
    AB_Positive,

    [Display(Name = "AB−")]
    AB_Negative,

    [Display(Name = "O+")]
    O_Positive,

    [Display(Name = "O−")]
    O_Negative
}
