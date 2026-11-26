namespace ShopApi.Models;

public class Order
{
    public int OrderId { get; set; }
    public string? OrderNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string OrderStatus { get; set; } = "Pending";
    public string? ShippingAddress { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Notes { get; set; }

    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
