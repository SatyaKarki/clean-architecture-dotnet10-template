using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Common.Models;
using MediatR;

namespace CleanArchitecture.Application.Products.Queries.GetProducts;

/// <summary>
/// Query to get all products with optional pagination.
/// </summary>
public record GetProductsQuery : IRequest<PaginatedList<ProductDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PaginatedList<ProductDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedList<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.Products
            .GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);

        var dtos = items.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Sku = p.Sku,
            Price = p.Price,
            Currency = p.Currency,
            StockQuantity = p.StockQuantity,
            Status = p.Status,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name,
            CreatedAt = p.CreatedAt,
            ModifiedAt = p.ModifiedAt
        });

        return PaginatedList<ProductDto>.Create(dtos, request.PageNumber, request.PageSize, totalCount);
    }
}
