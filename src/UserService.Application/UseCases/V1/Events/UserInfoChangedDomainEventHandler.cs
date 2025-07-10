using Microsoft.Extensions.Options;
using UserService.Application.Helper;
using UserService.Application.Mapping;
using UserService.Contract.EventBus.IntegrationEvents.UserInfo;
using UserService.Contract.Settings;

namespace UserService.Application.UseCases.V1.Events;

public sealed class UserInfoChangedDomainEventHandler(IRepositoryBase<OutboxEvent, Guid> outboxEventRepository, IOptions<KafkaSettings> kafkaSettings, IUnitOfWork unitOfWork) 
    : IDomainEventHandler<UserInfoCreatedDomainEvent>
{
    public async Task Handle(UserInfoCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        //Publish Event
        var integrationEvent = new UserInfoCreatedProfileIntegrationEvent
        {
            UserId = notification.UserInfo.Id,
            FullName = Mapper.MapFullNameDto(notification.UserInfo.FullName),
            Avatar = notification.UserInfo.Avatar.ToString(),
            PhoneNumber = notification.UserInfo.PhoneNumber,
            HospitalId = notification.HospitalId,
            Role = (int)notification.Role,
        };
         var outboxEvent =
             OutboxEventExtension.ToOutboxEvent(kafkaSettings.Value.UserTopic,
                 integrationEvent);
        await outboxEventRepository.AddAsync(outboxEvent);
        //await unitOfWork.SaveChangesAsync(cancellationToken);

    }
}