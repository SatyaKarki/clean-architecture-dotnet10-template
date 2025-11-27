using CleanArchitecture.Domain.Common;

namespace CleanArchitecture.Domain.Events;

/// <summary>
/// Domain event raised when a product is updated.
/// </summary>
public class ProductUpdatedEvent : BaseDomainEvent
{
    public Guid ProductId { get; }
    public string ProductName { get; }

    public ProductUpdatedEvent(Guid productId, string productName)
    {
        ProductId = productId;
        ProductName = productName;
    }
}
