using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Enums;
using CleanArchitecture.Domain.Events;
using CleanArchitecture.Domain.ValueObjects;

namespace CleanArchitecture.Domain.Entities;

/// <summary>
/// Product entity representing a product in the catalog.
/// </summary>
public class Product : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public string Sku { get; private set; } = null!;
    public decimal Price { get; private set; }
    public string Currency { get; private set; } = "USD";
    public int StockQuantity { get; private set; }
    public ProductStatus Status { get; private set; }
    public Guid? CategoryId { get; private set; }
    public Category? Category { get; private set; }

    private Product() { } // For EF Core

    public static Product Create(
        string name,
        string sku,
        decimal price,
        string currency = "USD",
        string? description = null,
        int stockQuantity = 0,
        Guid? categoryId = null)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = name,
            Sku = sku,
            Price = price,
            Currency = currency,
            Description = description,
            StockQuantity = stockQuantity,
            CategoryId = categoryId,
            Status = ProductStatus.Draft,
            CreatedAt = DateTime.UtcNow
        };

        product.AddDomainEvent(new ProductCreatedEvent(product.Id, product.Name));

        return product;
    }

    public void Update(string name, string? description, decimal price, string currency)
    {
        Name = name;
        Description = description;
        Price = price;
        Currency = currency;
        ModifiedAt = DateTime.UtcNow;

        AddDomainEvent(new ProductUpdatedEvent(Id, Name));
    }

    public void UpdateStock(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative", nameof(quantity));

        StockQuantity = quantity;
        ModifiedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        Status = ProductStatus.Active;
        ModifiedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        Status = ProductStatus.Inactive;
        ModifiedAt = DateTime.UtcNow;
    }

    public void Discontinue()
    {
        Status = ProductStatus.Discontinued;
        ModifiedAt = DateTime.UtcNow;
    }

    public void SetCategory(Guid? categoryId)
    {
        CategoryId = categoryId;
        ModifiedAt = DateTime.UtcNow;
    }

    public Money GetPrice() => Money.Create(Price, Currency);
}
