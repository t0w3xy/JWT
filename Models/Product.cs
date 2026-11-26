namespace ShopApi.Models;

public class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsAvailable { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }
    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<ProductReservation> Reservations { get; set; } = new List<ProductReservation>();
}
