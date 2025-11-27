using CleanArchitecture.Domain.Common;

namespace CleanArchitecture.Domain.Events;

/// <summary>
/// Domain event raised when a product is created.
/// </summary>
public class ProductCreatedEvent : BaseDomainEvent
{
    public Guid ProductId { get; }
    public string ProductName { get; }

    public ProductCreatedEvent(Guid productId, string productName)
    {
        ProductId = productId;
        ProductName = productName;
    }
}
