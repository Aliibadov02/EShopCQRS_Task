namespace EShop.Application.DTOS.Product;

public class AddCategoryDto
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
}