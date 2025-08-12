using FluentValidation;
using UserService.Contract.Services.PackageTypes.Commands;

namespace UserService.Contract.Services.PackageTypes.Validators;

public class CreatePackageTypeValidator : AbstractValidator<CreatePackageTypeCommand>
{
    public CreatePackageTypeValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Tên loại gói dịch vụ không được để trống!");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Mô tả tên loại gói dịch vụ không được để trống!");
    }
}