using UserService.Contract.Common.DomainErrors;
using UserService.Contract.DTOs.ServicePackage;
using UserService.Contract.Services.Hospitals.Responses;
using UserService.Contract.Services.ServicePackages.Queries;
using UserService.Contract.Services.ServicePackages.Responses;

namespace UserService.Application.UseCases.V1.Queries.ServicePackages;

public sealed class GetServicePackageByIdQueryHandler(ApplicationDbContext context) : IQueryHandler<GetServicePackageByIdQuery, Success<ServicePackageResponse>>
{
    public async Task<Result<Success<ServicePackageResponse>>> Handle(GetServicePackageByIdQuery request, CancellationToken cancellationToken)
    {
        var servicePackageFound = await context.ServicePackages
            .Include(x => x.PackageType)
            .Include(x => x.PackageFeatures)
            .FirstOrDefaultAsync(x => x.Id == request.ServicePackageId,  cancellationToken);
        if (servicePackageFound is null)
        {
            return Result.Failure<Success<ServicePackageResponse>>(ServicePackageErrors.ServicePackageNotFound);
        }
        var packageFeatures = servicePackageFound.PackageFeatures.Select(sp => new PackageFeatureDto()
        {
            Id = sp.Id,
            Name = sp.Name,
            Type = sp.Type.ToEnum<PackageFeatureTypeType, PackageFeatureTypeEnum>(),
            FeatureValue = MapPackageFeatureValueToDto(sp.Type, sp.Value)!,
            CreatedDate = sp.CreatedDate!.Value,
        }).ToList();
        AddNotFoundPackageFeatureTypeInPackageFeatures(packageFeatures);
        var response = new ServicePackageResponse()
        {
            Id = servicePackageFound.Id.ToString(),
            Name = servicePackageFound.Name,
            Description = servicePackageFound.Description,
            Price = servicePackageFound.Price,
            CreatedDate = servicePackageFound.CreatedDate!.Value,
            Features = packageFeatures,
            Type = new PackageTypeDto()
            {
                Id = servicePackageFound.PackageType.Id.ToString(),
                Name = servicePackageFound.PackageType.Name,
                CreatedDate = servicePackageFound.PackageType.CreatedDate!.Value,
            }
        };
        return Result.Success(new Success<ServicePackageResponse>(ServicePackageMessages.GetServicePackageByIdSuccessfully.GetMessage().Code, ServicePackageMessages.GetServicePackageByIdSuccessfully.GetMessage().Message, response));
    }
    
    private void AddNotFoundPackageFeatureTypeInPackageFeatures(List<PackageFeatureDto> packageFeatures)
    {
        var featureTypes = Enum.GetValues(typeof(PackageFeatureTypeEnum)).Cast<PackageFeatureTypeEnum>();
        var listFeatureTypesNotFoundFromPackageFeatures = featureTypes
            .Where(featureType => !packageFeatures.Select(hr => hr.Type).ToList().Contains(featureType)).ToList();
        listFeatureTypesNotFoundFromPackageFeatures.ForEach(featureType =>
        {
            packageFeatures.Add(new PackageFeatureDto
            {
                Type = featureType
            });
        });
    }
    
    private static PackageFeatureValueDto? MapPackageFeatureValueToDto(PackageFeatureTypeType featureType, PackageFeatureValue value)
    {
        return featureType switch
        {
            PackageFeatureTypeType.MaxConsultation when value is MaxConsultationValue maxConsultation =>
                new MaxConsultationDto("max_consultaion", maxConsultation.Value),

            PackageFeatureTypeType.AdditionalNotes when value is AdditionalNotesValue additionalNotes =>
                new AdditionalNotesDto("additional_notes", additionalNotes.Value),
            
            _ => null
        };
    }
}