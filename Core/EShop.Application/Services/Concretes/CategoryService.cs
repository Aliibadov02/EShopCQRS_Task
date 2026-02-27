using AutoMapper;
using EShop.Application.Common.Responses;
using EShop.Application.DTOS.Category;
using EShop.Application.Repositories;
using EShop.Application.Services.Abstracts;
using EShop.Domain.Entities.Concretes;
using EShop.Application.DTOS.Product;

namespace EShop.Application.Common.Responses;

public class CategoryService : ICategoryService
{
    private readonly ICategoryReadRepository _read;
    private readonly ICategoryWriteRepository _write;
    private readonly IMapper _mapper;

    public CategoryService(
        ICategoryReadRepository read,
        ICategoryWriteRepository write,
        IMapper mapper)
    {
        _read = read;
        _write = write;
        _mapper = mapper;
    }

    public async Task<ServiceResponse<List<CategoryDto>>> GetAllAsync()
    {
        var entities = await _read.GetAllAsync();
        var dtos = _mapper.Map<List<CategoryDto>>(entities);
        return ServiceResponse<List<CategoryDto>>.Ok(dtos);
    }

    public async Task<ServiceResponse<CategoryDto>> GetByIdAsync(int id)
    {
        var entity = await _read.GetByIdAsync(id);
        if (entity is null)
            return ServiceResponse<CategoryDto>.NotFound("Category tapılmadı");

        return ServiceResponse<CategoryDto>.Ok(_mapper.Map<CategoryDto>(entity));
    }

    public async Task<ServiceResponse<CategoryDto>> CreateAsync(AddCategoryDto dto)
    {
        var entity = _mapper.Map<Category>(dto);

        await _write.AddAsync(entity);
        await _write.SaveChangeAsync();

        var resultDto = _mapper.Map<CategoryDto>(entity);
        return ServiceResponse<CategoryDto>.Ok(resultDto, "Created", 201);
    }

    public async Task<ServiceResponse> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var entity = await _read.GetByIdAsync(id);
        if (entity is null)
            return ServiceResponse.Fail("Category tapılmadı", 404);

        _mapper.Map(dto, entity); 
        _write.Update(entity);
        await _write.SaveChangeAsync();

        return ServiceResponse.Ok("Updated", 204);
    }

    public async Task<ServiceResponse> DeleteAsync(int id)
    {
        var entity = await _read.GetByIdAsync(id);
        if (entity is null)
            return ServiceResponse.Fail("Category tapılmadı", 404);

        await _write.Delete(id);
        await _write.SaveChangeAsync();

        return ServiceResponse.Ok("Deleted", 204);
    }
}