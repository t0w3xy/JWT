using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

public class CartItemDto : IHasId
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public ProductShortDto Product { get; set; } = null!;
    public int Quantity { get; set; }
    public DateTime AddedAt { get; set; }
}

public class CreateCartItemDto
{
    public int CartId { get; set; }
    public int ProductId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDto
{
    public int CartId { get; set; }
    public int ProductId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
}

public class PatchCartItemDto
{
    public int? CartId { get; set; }
    public int? ProductId { get; set; }
    [Range(1, int.MaxValue)] public int? Quantity { get; set; }
}
