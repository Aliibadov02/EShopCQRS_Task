using MediatR;
using EShop.Application.DTOS;
using EShop.Application.DTOS.Product; 

namespace EShop.Application.Features.Products.Queries.GetAllProducts;


public sealed record GetAllProductsQuery(PaginationDTO Pagination)
    : IRequest<object>;