namespace BanGachApp.Models.Products;

public class ProductDto
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public int? CategoryId { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
