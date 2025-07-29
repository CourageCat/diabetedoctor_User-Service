using UserService.Contract.Helpers;

namespace UserService.Domain.Events;

public record UserChangedAvatarDomainEvent(Guid Id, Guid UserId, string Avatar) : IDomainEvent
{
    public static UserChangedAvatarDomainEvent CreateChangedAvatarEvent(Guid userId, string avatar)
    {
        var id = new UuidV7().Value;
        return new UserChangedAvatarDomainEvent(id, userId, avatar);
    }
}