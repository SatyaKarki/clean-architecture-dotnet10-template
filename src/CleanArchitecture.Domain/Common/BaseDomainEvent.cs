using MediatR;

namespace CleanArchitecture.Domain.Common;

/// <summary>
/// Base class for domain events.
/// </summary>
public abstract class BaseDomainEvent : INotification
{
    public DateTime OccurredOn { get; protected set; } = DateTime.UtcNow;
}
