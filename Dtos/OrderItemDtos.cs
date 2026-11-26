using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

public class OrderItemDto : IHasId
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public ProductShortDto Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}

// UnitPrice/TotalPrice клиент не передаёт — берутся из цены товара
public class CreateOrderItemDto
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
}

// Перенос позиции в другой заказ не поддерживается
public class UpdateOrderItemDto
{
    public int ProductId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
}

public class PatchOrderItemDto
{
    public int? ProductId { get; set; }
    [Range(1, int.MaxValue)] public int? Quantity { get; set; }
}
