using UserService.Contract.Services.Hospital;

namespace UserService.Application.UseCases.V1.Hospital;

public sealed class CreateHospitalCommandHandler
    (IUnitOfWork unitOfWork)
    : ICommandHandler<Command.CreateHospitalCommand>
{
    public async Task<Result> Handle(Command.CreateHospitalCommand command, CancellationToken cancellationToken)
    {
        await ValidateBeforeCreateHospital(command);

        var hospitalEntity = MapToHospital(command);

        await SaveToDatabase(hospitalEntity);

        return Result.Success(new Success(HospitalMessage.CreateHospitalSuccessfully.GetMessage().Code,
            HospitalMessage.CreateHospitalSuccessfully.GetMessage().Message));
    }

    private async Task ValidateBeforeCreateHospital(Command.CreateHospitalCommand command)
    {
        var isValidate = await unitOfWork.HospitalRepository
            .AnyAsync(hp => hp.Name == command.Name);

        if (isValidate == true)
            throw new HospitalException.HospitalNameExistException();
    }

    private Domain.Models.Hospital MapToHospital(Command.CreateHospitalCommand command)
    {
        var id = Guid.NewGuid();
        var hospitalEntity = Domain.Models.Hospital
            .Create(id: id,
            name: command.Name,
            email: command.Email,
            address: command.Address,
            description: command.Description,
            contactNumber: command.ContactNumber,
            establishedDate: command.EstablishedDate);

        return hospitalEntity;
    }

    private async Task<bool> SaveToDatabase(Domain.Models.Hospital hospitalEntity)
    {
        unitOfWork.HospitalRepository.Add(hospitalEntity);
        await unitOfWork.SaveChangesAsync();
        
        return true;
    }
}
