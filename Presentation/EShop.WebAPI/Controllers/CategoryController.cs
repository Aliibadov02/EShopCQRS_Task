using Microsoft.AspNetCore.Mvc;
using EShop.Application.DTOS.Category;
using EShop.Application.Services.Abstracts;
using EShop.Application.Common.Responses;
using EShop.Application.DTOS.Product;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        ServiceResponse<List<CategoryDto>> res = await _service.GetAllAsync();
        return StatusCode(res.StatusCode, res);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        ServiceResponse<CategoryDto> res = await _service.GetByIdAsync(id);
        return StatusCode(res.StatusCode, res);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AddCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ServiceResponse.Fail("Validation error", 400));

        ServiceResponse<CategoryDto> res = await _service.CreateAsync(dto);
        return StatusCode(res.StatusCode, res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ServiceResponse.Fail("Validation error", 400));

        ServiceResponse res = await _service.UpdateAsync(id, dto);
        return StatusCode(res.StatusCode, res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        ServiceResponse res = await _service.DeleteAsync(id);
        return StatusCode(res.StatusCode, res);
    }
}