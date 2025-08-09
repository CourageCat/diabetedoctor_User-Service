using FluentValidation;
using UserService.Contract.Services.ServicePackages.Commands;

namespace UserService.Contract.Services.ServicePackages.Validators;

public class CreateServicePackageValidator 
    : AbstractValidator<CreateServicePackageCommand>
{
    public CreateServicePackageValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Không được để trống tên của gói dịch vụ!");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Không được để trống mô tả của gói dịch vụ!");
        RuleFor(x => x.Price).NotNull().WithMessage("Không được để trống giá của gói dịch vụ!").Must(x => x > 0)
            .WithMessage("Giá tiền của gói dịch vụ phải lớn hơn 0");
        RuleFor(x => x.PackageFeatures)
            .NotNull().WithMessage("Danh sách tính năng gói không được để trống.")
            .NotEmpty().WithMessage("Phải có ít nhất một tính năng gói.")
            .ForEach(feature =>
            {
                feature.ChildRules(featureRules =>
                {
                    featureRules.RuleFor(f => f.Type)
                        .IsInEnum()
                        .WithMessage("Loại tính năng không hợp lệ.");

                    featureRules.RuleFor(f => f.Value)
                        .NotNull()
                        .WithMessage("Giá trị tính năng không được để trống.");

                    featureRules.RuleFor(f => f.Description)
                        .NotEmpty()
                        .WithMessage("Mô tả không được để trống.");
                });
            });
    }
}