using MediatR;
using EShop.Application.DTOS.Product;

namespace EShop.Application.Features.Products.Commands.AddProduct;

public sealed record AddProductCommand(AddProductDto Model) : IRequest<bool>;