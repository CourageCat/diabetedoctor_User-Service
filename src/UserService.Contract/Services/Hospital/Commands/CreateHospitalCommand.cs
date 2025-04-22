namespace UserService.Contract.Services.Hospital.Commands;

public record CreateHospitalCommand(string Name,
      string Address, string Description, string ContactNumber, DateTime EstablishedDate, string Email, IFormFile Logo) : ICommand;