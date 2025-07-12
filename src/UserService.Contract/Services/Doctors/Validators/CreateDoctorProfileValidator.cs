using FluentValidation;
using UserService.Contract.Services.Doctors.Commands;

namespace UserService.Contract.Services.Doctors.Validators
{
    public class UpdatePostValidator : AbstractValidator<CreateDoctorCommand>
    {
        public UpdatePostValidator()
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Số điện thoại không được để trống!")
                .Matches(@"^(0\d{9}|\+84\d{9})$")
                .WithMessage("Số điện thoại phải có 10 chữ số và bắt đầu bằng 0 hoặc +84.");
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("Tên đầu không được để trống!");
            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("Tên cuối không được để trống!");
            RuleFor(x => x.DateOfBirth)
                .NotEmpty()
                .WithMessage("Ngày sinh không được để trống!");

            RuleFor(x => x.Gender)
                .NotEmpty()
                .WithMessage("Giới tính không được để trống!");

            RuleFor(x => x.Avatar)
                .NotEmpty()
                .WithMessage("Ảnh đại diện không được để trống!");

            RuleFor(x => x.NumberOfExperiences)
                .NotEmpty()
                .WithMessage("Số năm kinh nghiệm của bác sĩ không được để trống!");
            
            RuleFor(x => x.Position)
                .NotEmpty()
                .WithMessage("Vị trí không được để trống!");

            RuleFor(x => x.Introduction)
                .NotEmpty()
                .WithMessage("Thông tin giới thiệu không được để trống!");

            RuleFor(x => x.Images)
                .NotEmpty()
                .WithMessage("Các hình ảnh về bác sĩ không được để trống!");
        }
    }
}
