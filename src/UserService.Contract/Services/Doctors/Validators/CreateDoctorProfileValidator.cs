using FluentValidation;
using UserService.Contract.Services.Doctors.Commands;

namespace UserService.Contract.Services.Doctors.Validators
{
    public class CreateDoctorValidator : AbstractValidator<CreateDoctorCommand>
    {
        public CreateDoctorValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("Không được để trống TÊN");
            
            RuleFor(x => x.MiddleName)
                .NotEmpty()
                .WithMessage("Không được để trống TÊN ĐỆM");
            
            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("Không được để trống HỌ.");
            
            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage("Số điện thoại không được để trống!")
                .Matches(@"^(0\d{9}|\+84\d{9})$")
                .WithMessage("Số điện thoại phải có 10 chữ số và bắt đầu bằng 0 hoặc +84.");
            
            RuleFor(x => x.DateOfBirth)
                .NotEmpty()
                .WithMessage("Ngày sinh không được để trống!");

            RuleFor(x => x.Gender)
                .IsInEnum()
                .WithMessage("Giới tính không hợp lệ");

            RuleFor(x => x.AvatarId)
                .NotEmpty()
                .WithMessage("Ảnh đại diện không được để trống!");

            RuleFor(x => x.NumberOfExperiences)
                .NotEmpty()
                .WithMessage("Số năm kinh nghiệm của bác sĩ không được để trống!");
            
            RuleFor(x => x.Position)
                .IsInEnum()
                .WithMessage("Vị trí không được để trống!");

            RuleFor(x => x.Introduction)
                .NotEmpty()
                .WithMessage("Thông tin về bác sĩ không được để trống!");
        }
    }
}
