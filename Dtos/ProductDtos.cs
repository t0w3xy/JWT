using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

public class ProductShortDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = "";
    public decimal Price { get; set; }
}

// чтение (с вложенной категорией)
public class ProductDto : IHasId
{
    public int Id { get; set; }
    public string ProductName { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsAvailable { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ImageUrl { get; set; }
    public CategoryShortDto Category { get; set; } = null!;
}

public class CreateProductDto
{
    [Required, StringLength(200)] public string ProductName { get; set; } = "";
    public string? Description { get; set; }
    [Range(0, double.MaxValue)] public decimal Price { get; set; }
    [Range(0, int.MaxValue)] public int StockQuantity { get; set; }
    public int CategoryId { get; set; }
    public bool IsAvailable { get; set; } = true;
    [StringLength(500)] public string? ImageUrl { get; set; }
}

public class UpdateProductDto
{
    [Required, StringLength(200)] public string ProductName { get; set; } = "";
    public string? Description { get; set; }
    [Range(0, double.MaxValue)] public decimal Price { get; set; }
    [Range(0, int.MaxValue)] public int StockQuantity { get; set; }
    public int CategoryId { get; set; }
    public bool IsAvailable { get; set; }
    [StringLength(500)] public string? ImageUrl { get; set; }
}

public class PatchProductDto
{
    [StringLength(200)] public string? ProductName { get; set; }
    public string? Description { get; set; }
    [Range(0, double.MaxValue)] public decimal? Price { get; set; }
    [Range(0, int.MaxValue)] public int? StockQuantity { get; set; }
    public int? CategoryId { get; set; }
    public bool? IsAvailable { get; set; }
    [StringLength(500)] public string? ImageUrl { get; set; }
}
