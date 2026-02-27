using MediatR;
using Microsoft.AspNetCore.Mvc;
using EShop.Application.DTOS;
using EShop.Application.DTOS.Product;
using EShop.Application.Features.Products.Queries.GetAllProducts;
using EShop.Application.Features.Products.Commands.AddProduct;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDTO model)
        => Ok(await _mediator.Send(new GetAllProductsQuery(model)));

    [HttpPost("AddProduct")]
    public async Task<IActionResult> AddProduct([FromBody] AddProductDto model)
    {
        if (!ModelState.IsValid)
            return BadRequest(model);

        var result = await _mediator.Send(new AddProductCommand(model));

        if (!result)
            return BadRequest();

        return StatusCode(204);
    }
}