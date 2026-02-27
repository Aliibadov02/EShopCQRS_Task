using MediatR;
using EShop.Application.Repositories;
using EShop.Domain.Entities.Concretes;

namespace EShop.Application.Features.Products.Commands.AddProduct;

public sealed class AddProductCommandHandler : IRequestHandler<AddProductCommand, bool>
{
    private readonly IProductWriteRepository _productWriteRepository;

    public AddProductCommandHandler(IProductWriteRepository productWriteRepository)
    {
        _productWriteRepository = productWriteRepository;
    }

    public async Task<bool> Handle(AddProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new Product
            {
                Name = request.Model.Name,
                Description = request.Model.Description,
                Price = (double?)request.Model.Price,
                Stock = request.Model.Stock,
                CategoryId = request.Model.CategoryId
            };

            await _productWriteRepository.AddAsync(entity);
            await _productWriteRepository.SaveChangeAsync();

            return true;
        }
        catch
        {
            // əvvəlki service bool qaytarırdısa, failure-da false saxlayırıq
            return false;
        }
    }
}