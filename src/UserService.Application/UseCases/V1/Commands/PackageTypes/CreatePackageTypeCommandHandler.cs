using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.PackageTypes.Commands;

namespace UserService.Application.UseCases.V1.Commands.PackageTypes;

public sealed class CreatePackageTypeCommandHandler : ICommandHandler<CreatePackageTypeCommand, Success>
{
    private readonly IRepositoryBase<AdminProfile, Guid> _adminProfileRepository;
    private readonly IRepositoryBase<PackageType, Guid> _packageTypeRepository;

    public CreatePackageTypeCommandHandler(IRepositoryBase<AdminProfile, Guid> adminProfileRepository, IRepositoryBase<PackageType, Guid> packageTypeRepository)
    {
        _adminProfileRepository = adminProfileRepository;
        _packageTypeRepository = packageTypeRepository;
    }
    
    public async Task<Result<Success>> Handle(CreatePackageTypeCommand command, CancellationToken cancellationToken)
    {
        var adminFound = await _adminProfileRepository.FindSingleAsync(admin => admin.UserId == command.AdminId,  cancellationToken);
        if (adminFound is null)
        {
            return Result.Failure<Success>(AdminErrors.AdminNotFound);
        }

        var packageTypeNameDuplicated = await _packageTypeRepository.AnyAsync(type => type.Name == command.Name, cancellationToken);
        if (packageTypeNameDuplicated)
        {
            return Result.Failure<Success>(PackageTypeErrors.PackageTypeNameDuplicated);
        }

        var packageTypeId = new UuidV7().Value;
        var packageTypeAdded = PackageType.Create(packageTypeId, command.Name, command.Description, adminFound.Id);
        _packageTypeRepository.Add(packageTypeAdded);
        return Result.Success(new Success(PackageTypeMessages.CreatePackageTypeSuccessfully.GetMessage().Code, PackageTypeMessages.CreatePackageTypeSuccessfully.GetMessage().Message));
    }
}