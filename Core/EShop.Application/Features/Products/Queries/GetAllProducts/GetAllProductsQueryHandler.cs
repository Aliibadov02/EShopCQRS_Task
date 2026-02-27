using MediatR;
using Microsoft.EntityFrameworkCore;
using EShop.Application.Repositories;

namespace EShop.Application.Features.Products.Queries.GetAllProducts;

public sealed class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, object>
{
    private readonly IProductReadRepository _productReadRepository;

    public GetAllProductsQueryHandler(IProductReadRepository productReadRepository)
    {
        _productReadRepository = productReadRepository;
    }

    public async Task<object> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Pagination.Page <= 0 ? 1 : request.Pagination.Page;
        var size = request.Pagination.PageSize <= 0 ? 10 : request.Pagination.PageSize;

        var items = await _productReadRepository.Query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return items;
    }
}