using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

// чтение (с вложенными пользователем и позициями заказа)
public class OrderDto : IHasId
{
    public int Id { get; set; }
    public string? OrderNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string OrderStatus { get; set; } = "";
    public string? ShippingAddress { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Notes { get; set; }
    public UserShortDto User { get; set; } = null!;
    public List<OrderItemDto> Items { get; set; } = new();
}

public class CreateOrderLineDto
{
    public int ProductId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
}

// Заказ создаётся сразу с позициями; цены и итог считает сервис
public class CreateOrderDto
{
    public int UserId { get; set; }
    [StringLength(50)] public string? OrderNumber { get; set; }
    [StringLength(500)] public string? ShippingAddress { get; set; }
    [StringLength(50)] public string? PaymentMethod { get; set; }
    public string? Notes { get; set; }
    public List<CreateOrderLineDto> Items { get; set; } = new();
}

// Позиции меняются через /api/orderitems
public class UpdateOrderDto
{
    public int UserId { get; set; }
    [Required, StringLength(50)] public string OrderStatus { get; set; } = "";
    [StringLength(500)] public string? ShippingAddress { get; set; }
    [StringLength(50)] public string? PaymentMethod { get; set; }
    public string? Notes { get; set; }
}

public class PatchOrderDto
{
    public int? UserId { get; set; }
    [StringLength(50)] public string? OrderStatus { get; set; }
    [StringLength(500)] public string? ShippingAddress { get; set; }
    [StringLength(50)] public string? PaymentMethod { get; set; }
    public string? Notes { get; set; }
}
