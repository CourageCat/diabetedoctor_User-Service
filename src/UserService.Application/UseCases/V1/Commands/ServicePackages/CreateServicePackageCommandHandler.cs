using UserService.Contract.Common.DomainErrors;
using UserService.Contract.DTOs.ServicePackage;
using UserService.Contract.Services.ServicePackages.Commands;

namespace UserService.Application.UseCases.V1.Commands.ServicePackages;

public sealed class CreateServicePackageCommandHandler : ICommandHandler<CreateServicePackageCommand, Success>
{
    private readonly IRepositoryBase<PackageFeature, Guid> _packageFeaturesRepository;
    private readonly IRepositoryBase<PackageType, Guid> _packageTypeRepository;
    private readonly IRepositoryBase<ServicePackage, Guid> _servicePackageRepository;
    private readonly IRepositoryBase<AdminProfile, Guid> _adminProfileRepository;

    public CreateServicePackageCommandHandler(IRepositoryBase<PackageFeature, Guid> packageFeaturesRepository, IRepositoryBase<PackageType, Guid> packageTypeRepository, IRepositoryBase<ServicePackage, Guid> servicePackageRepository, IRepositoryBase<AdminProfile, Guid> adminProfileRepository)
    {
        _packageFeaturesRepository = packageFeaturesRepository;
        _packageTypeRepository = packageTypeRepository;
        _servicePackageRepository = servicePackageRepository;
        _adminProfileRepository = adminProfileRepository;
    }

    public async Task<Result<Success>> Handle(CreateServicePackageCommand command, CancellationToken cancellationToken)
    {
        var adminFound = await _adminProfileRepository.FindSingleAsync(admin => admin.UserId == command.UserId,  cancellationToken);
        if (adminFound is null)
        {
            return FailureFromMessage<Success>(AdminErrors.AdminNotFound);
        }
        var packageTypeFound = await _packageTypeRepository.AnyAsync(p => p.Id == command.PackageTypeId, cancellationToken);
        if (!packageTypeFound)
        {
            return FailureFromMessage<Success>(PackageTypeErrors.PackageTypeNotFound);
        }

        var servicePackageId = new UuidV7().Value;
        var packageFeaturesCreated = CreatePackageFeatures(adminFound.Id, command.PackageFeatures, servicePackageId);
        if (packageFeaturesCreated.IsFailure)
        {
            return FailureFromMessage<Success>(packageFeaturesCreated.Error);
        }
        var servicePackageAdded = ServicePackage.Create(servicePackageId, command.Name, command.Description, command.Price, command.PackageTypeId, adminFound.Id, packageFeaturesCreated.Value);
        _servicePackageRepository.Add(servicePackageAdded);        
        return Result.Success(new Success(ServicePackageMessages.CreateServicePackageSuccessfully.GetMessage().Code, ServicePackageMessages.CreateServicePackageSuccessfully.GetMessage().Message));
    }
    
    private Result<List<PackageFeature>> CreatePackageFeatures(Guid adminId, List<PackageFeatureRequestDto> packageFeaturesInRequest, Guid servicePackageId)
    {
        var packageFeatures = new List<PackageFeature>();

        var isAddedMaxConsultation = false;
        var isAddedAdditionalNote = false;
        foreach (var pk in packageFeaturesInRequest)
        {
            switch (pk.Type)
            {
                case PackageFeatureTypeEnum.MaxConsultation:
                    if (isAddedMaxConsultation)
                    {
                        return FailureFromMessage<List<PackageFeature>>(PackageFeatureErrors.PackageFeatureDuplicated);        
                    }
                    if (!int.TryParse(pk.Value.ToString(), out var requestDoubleValue))
                    {
                        return FailureFromMessage<List<PackageFeature>>(PackageFeatureErrors.PackageFeatureValueNotValid);
                    }
                    var maxConsultationFeatureValue = MaxConsultationValue.Of(requestDoubleValue);
                    var maxConsultationFeatureId = new UuidV7().Value;
                    var maxConsultationFeatureName = $"{pk.Type.GetDescription()} có {requestDoubleValue} lượt tư vấn";
                    var maxConsultationFeature = PackageFeature.Create(maxConsultationFeatureId, PackageFeatureTypeType.MaxConsultation,
                        maxConsultationFeatureName, maxConsultationFeatureValue, pk.Description, adminId, servicePackageId);
                    packageFeatures.Add(maxConsultationFeature);
                    isAddedMaxConsultation = true;
                    break;
                case PackageFeatureTypeEnum.AdditionalNotes:
                    if (isAddedAdditionalNote)
                    {
                        return FailureFromMessage<List<PackageFeature>>(PackageFeatureErrors.PackageFeatureDuplicated);        
                    }
                    var requestStringValue = pk.Value.ToString();
                    var additionalNotesFeatureValue = AdditionalNotesValue.Of(requestStringValue!);
                    var additionalNotesFeatureId = new UuidV7().Value;
                    var additionalNotesFeatureName = $"{pk.Type.GetDescription()}: {requestStringValue}";
                    var additionalNotesFeature = PackageFeature.Create(additionalNotesFeatureId, PackageFeatureTypeType.AdditionalNotes,
                        additionalNotesFeatureName, additionalNotesFeatureValue, pk.Description, adminId, servicePackageId);
                    packageFeatures.Add(additionalNotesFeature);
                    isAddedAdditionalNote = true;
                    break;
            }
        }

        return Result.Success(packageFeatures);
    }

    
    private static Result<T> FailureFromMessage<T>(Error error)
    {
        return Result.Failure<T>(error);
    }
}