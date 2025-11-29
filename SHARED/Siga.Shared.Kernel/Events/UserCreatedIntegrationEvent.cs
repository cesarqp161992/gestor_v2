using Siga.Shared.Kernel.Interfaces;

namespace Siga.Shared.Kernel.Events;

public sealed class UserCreatedIntegrationEvent : IIntegrationEvent
{
    public Guid Id { get; }
    public DateTime OccurredOn { get; }
    public string UserId { get; }
    public string UserName { get; }

    public UserCreatedIntegrationEvent(string userId, string userName)
    {
        Id = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
        UserId = userId;
        UserName = userName;
    }
}
