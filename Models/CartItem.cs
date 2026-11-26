namespace ShopApi.Models;

public class CartItem
{
    public int CartItemId { get; set; }
    public int Quantity { get; set; }
    public DateTime AddedAt { get; set; }

    public int CartId { get; set; }
    public virtual Cart Cart { get; set; } = null!;

    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;
}
