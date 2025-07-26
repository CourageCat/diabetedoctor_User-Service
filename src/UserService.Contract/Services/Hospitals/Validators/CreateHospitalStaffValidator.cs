using FluentValidation;
using UserService.Contract.Services.Hospitals.Commands;

namespace UserService.Contract.Services.Hospitals.Validators;

public class CreateHospitalStaffValidator : AbstractValidator<CreateHospitalStaffCommand>
{
    public CreateHospitalStaffValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("Không được để trống TÊN");
            
        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Không được để trống HỌ.");
            
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email bệnh viện không được để trống")
            .EmailAddress()
            .WithMessage("Email phải đúng định dạng!");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .WithMessage("Ngày sinh không được để trống!");

        RuleFor(x => x.Gender)
            .IsInEnum()
            .WithMessage("Giới tính không hợp lệ");

        RuleFor(x => x.AvatarId)
            .NotEmpty()
            .WithMessage("Ảnh đại diện không được để trống!");
        
        RuleFor(x => x.HospitalId)
            .NotEmpty()
            .WithMessage("Thiếu bệnh viện mà nhân viên này trực thuộc!");
    }
}