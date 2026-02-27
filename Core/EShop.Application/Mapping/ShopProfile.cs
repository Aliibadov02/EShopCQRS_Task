using AutoMapper;
using EShop.Domain.Entities.Concretes;
using EShop.Application.DTOS.Category;
using EShop.Application.DTOS.Product;

namespace EShop.Application.Mappings;

public class ShopProfile : Profile
{
    public ShopProfile()
    {
        
        CreateMap<Category, CategoryDto>();

        
        CreateMap<AddCategoryDto, Category>();

        CreateMap<UpdateCategoryDto, Category>();




        
    }
}