using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Enums;
using FluentAssertions;

namespace CleanArchitecture.Domain.UnitTests.Entities;

public class ProductTests
{
    [Fact]
    public void Create_WithValidParameters_ShouldCreateProduct()
    {
        // Arrange
        var name = "Test Product";
        var sku = "SKU-001";
        var price = 99.99m;
        var currency = "USD";

        // Act
        var product = Product.Create(name, sku, price, currency);

        // Assert
        product.Should().NotBeNull();
        product.Id.Should().NotBeEmpty();
        product.Name.Should().Be(name);
        product.Sku.Should().Be(sku);
        product.Price.Should().Be(price);
        product.Currency.Should().Be(currency);
        product.Status.Should().Be(ProductStatus.Draft);
        product.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        product.DomainEvents.Should().HaveCount(1);
    }

    [Fact]
    public void Update_ShouldUpdateProductProperties()
    {
        // Arrange
        var product = Product.Create("Original Name", "SKU-001", 50.00m);
        var newName = "Updated Name";
        var newDescription = "New Description";
        var newPrice = 75.00m;
        var newCurrency = "EUR";

        // Act
        product.Update(newName, newDescription, newPrice, newCurrency);

        // Assert
        product.Name.Should().Be(newName);
        product.Description.Should().Be(newDescription);
        product.Price.Should().Be(newPrice);
        product.Currency.Should().Be(newCurrency);
        product.ModifiedAt.Should().NotBeNull();
    }

    [Fact]
    public void Activate_ShouldSetStatusToActive()
    {
        // Arrange
        var product = Product.Create("Test Product", "SKU-001", 50.00m);

        // Act
        product.Activate();

        // Assert
        product.Status.Should().Be(ProductStatus.Active);
    }

    [Fact]
    public void Deactivate_ShouldSetStatusToInactive()
    {
        // Arrange
        var product = Product.Create("Test Product", "SKU-001", 50.00m);
        product.Activate();

        // Act
        product.Deactivate();

        // Assert
        product.Status.Should().Be(ProductStatus.Inactive);
    }

    [Fact]
    public void UpdateStock_WithValidQuantity_ShouldUpdateStockQuantity()
    {
        // Arrange
        var product = Product.Create("Test Product", "SKU-001", 50.00m);
        var newQuantity = 100;

        // Act
        product.UpdateStock(newQuantity);

        // Assert
        product.StockQuantity.Should().Be(newQuantity);
    }

    [Fact]
    public void UpdateStock_WithNegativeQuantity_ShouldThrowException()
    {
        // Arrange
        var product = Product.Create("Test Product", "SKU-001", 50.00m);

        // Act & Assert
        var act = () => product.UpdateStock(-10);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*negative*");
    }
}
