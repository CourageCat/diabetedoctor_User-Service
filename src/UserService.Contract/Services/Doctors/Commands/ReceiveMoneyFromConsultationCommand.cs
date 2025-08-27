namespace UserService.Contract.Services.Doctors.Commands;

public record ReceiveMoneyFromConsultationCommand : ICommand
{
    public string ConversationId { get; init; } = null!;
    public Guid UserId { get; init; }
    public double ConsultationFee { get; init; }    
}