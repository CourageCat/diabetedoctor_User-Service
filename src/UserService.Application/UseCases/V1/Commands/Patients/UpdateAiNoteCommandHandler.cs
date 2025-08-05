using Microsoft.AspNetCore.Http;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class UpdateAiNoteCommandHandler :  ICommandHandler<UpdateAiNoteCommand, Success>
{
    
    public Task<Result<Success>> Handle(UpdateAiNoteCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}