using MediatR;
using Siga.Shared.Kernel.Events;
using System.Threading;
using System.Threading.Tasks;

namespace Siga.Modules.Notifications.Application.Handlers;

public class UserCreatedIntegrationEventHandler : INotificationHandler<UserCreatedIntegrationEvent>
{
    public Task Handle(UserCreatedIntegrationEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"User created event received for user: {notification.UserName} ({notification.UserId})");
        return Task.CompletedTask;
    }
}
