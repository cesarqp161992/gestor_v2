using MediatR;

namespace Siga.Shared.Kernel.Interfaces;

public interface IIntegrationEvent : INotification
{
    Guid Id { get; }
    DateTime OccurredOn { get; }
}
