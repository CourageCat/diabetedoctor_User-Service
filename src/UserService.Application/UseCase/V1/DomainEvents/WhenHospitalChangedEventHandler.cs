using UserService.Contract.Services.Hospital;

namespace UserService.Application.UseCase.V1.DomainEvents;

public sealed class WhenHospitalChangedEventHandler
    : IDomainEventHandler<HospitalCreatedEvent>
{
    public Task Handle(HospitalCreatedEvent hospitalCreatedEvent, CancellationToken cancellationToken)
    {
        // Gửi event đi sang auth service để tạo tài khoản
        throw new NotImplementedException("Haizz");
    }
}
