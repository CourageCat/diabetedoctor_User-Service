using UserService.Contract.Services.Hospitals.Commands;

namespace UserService.Application.UseCases.V1.Commands.Hospitals;

public sealed class UpdateHospitalCommandHandler : ICommandHandler<UpdateHospitalCommand, Success>
{
    private readonly IRepositoryBase<HospitalProfile, Guid> _hospitalRepository;
    private readonly IRepositoryBase<Media, Guid> _mediaRepository;
    
    public async Task<Result<Success>> Handle(UpdateHospitalCommand request, CancellationToken cancellationToken)
    {
        return Result.Success(new Success("", ""));
    }
}