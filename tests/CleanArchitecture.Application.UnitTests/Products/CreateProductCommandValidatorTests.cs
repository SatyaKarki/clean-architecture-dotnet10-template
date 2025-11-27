using CleanArchitecture.Application.Products.Commands.CreateProduct;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace CleanArchitecture.Application.UnitTests.Products;

public class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator;

    public CreateProductCommandValidatorTests()
    {
        _validator = new CreateProductCommandValidator();
    }

    [Fact]
    public void Validate_WithValidCommand_ShouldNotHaveErrors()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "Test Product",
            Sku = "SKU-001",
            Price = 99.99m,
            Currency = "USD",
            StockQuantity = 10
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyName_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "",
            Sku = "SKU-001",
            Price = 99.99m,
            Currency = "USD"
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_WithEmptySku_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "Test Product",
            Sku = "",
            Price = 99.99m,
            Currency = "USD"
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Sku);
    }

    [Fact]
    public void Validate_WithNegativePrice_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "Test Product",
            Sku = "SKU-001",
            Price = -10m,
            Currency = "USD"
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Fact]
    public void Validate_WithInvalidCurrency_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "Test Product",
            Sku = "SKU-001",
            Price = 99.99m,
            Currency = "US" // Should be 3 characters
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Currency);
    }

    [Fact]
    public void Validate_WithNegativeStockQuantity_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "Test Product",
            Sku = "SKU-001",
            Price = 99.99m,
            Currency = "USD",
            StockQuantity = -5
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.StockQuantity);
    }

    [Fact]
    public void Validate_WithTooLongName_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = new string('a', 201), // Max is 200
            Sku = "SKU-001",
            Price = 99.99m,
            Currency = "USD"
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }
}
