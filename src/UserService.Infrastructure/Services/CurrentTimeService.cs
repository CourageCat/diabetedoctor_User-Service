namespace UserService.Infrastructure.Services;

public class CurrentTimeService : ICurrentTimeService
{
    public DateTime GetCurrentTime() => DateTime.UtcNow;
}

