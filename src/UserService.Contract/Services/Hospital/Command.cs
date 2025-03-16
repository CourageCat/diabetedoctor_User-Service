using Microsoft.AspNetCore.Http;

namespace UserService.Contract.Services.Hospital;

public static class Command
{
    public record CreateHospitalCommand(string Name,
        string Address, string Description, string ContactNumber, DateTime EstablishedDate, string Email, IFormFile Logo) : ICommand;
}
