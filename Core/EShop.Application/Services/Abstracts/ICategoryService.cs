using EShop.Application.Common.Responses;
using EShop.Application.DTOS.Category;
using EShop.Application.DTOS.Product;

namespace EShop.Application.Services.Abstracts;

public interface ICategoryService
{
    Task<ServiceResponse<List<CategoryDto>>> GetAllAsync();
    Task<ServiceResponse<CategoryDto>> GetByIdAsync(int id);
    Task<ServiceResponse<CategoryDto>> CreateAsync(AddCategoryDto dto);
    Task<ServiceResponse> UpdateAsync(int id, UpdateCategoryDto dto);
    Task<ServiceResponse> DeleteAsync(int id);
}