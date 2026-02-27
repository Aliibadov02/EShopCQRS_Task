using Microsoft.Extensions.DependencyInjection;
using EShop.Application.Behaviors.Common.Query.Product.GetAll;
using EShop.Application.Features.Products.Queries.GetAllProducts;

namespace EShop.Application;

public static class  RegisterService
{
    public static void AddApplicationRegister(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(GetAllProductsQueryHandler).Assembly));
    }
}