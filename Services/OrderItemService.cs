using AutoMapper;
using ShopApi.Dtos;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public interface IOrderItemService : ICrudService<OrderItemDto, CreateOrderItemDto, UpdateOrderItemDto, PatchOrderItemDto> { }

/// <summary>
/// Позиции заказа. Любое изменение позиции пересчитывает TotalAmount родительского заказа —
/// оба изменения (позиция + заказ) уходят в БД одним SaveChangesAsync из базового класса.
/// </summary>
public class OrderItemService
    : CrudService<OrderItem, OrderItemDto, CreateOrderItemDto, UpdateOrderItemDto, PatchOrderItemDto>, IOrderItemService
{
    private readonly IOrderRepository _orders;
    private readonly IProductRepository _products;

    public OrderItemService(IOrderItemRepository repository, IOrderRepository orders,
        IProductRepository products, IMapper mapper) : base(repository, mapper)
    {
        _orders = orders;
        _products = products;
    }

    protected override async Task BeforeCreateAsync(OrderItem item, CreateOrderItemDto dto, CancellationToken ct)
    {
        var order = await _orders.GetByIdAsync(dto.OrderId, ct)
            ?? throw new InvalidOperationException($"Заказ с Id {dto.OrderId} не найден.");
        var product = await _products.GetByIdAsync(dto.ProductId, ct)
            ?? throw new InvalidOperationException($"Товар с Id {dto.ProductId} не найден.");

        item.UnitPrice = product.Price;
        item.TotalPrice = product.Price * item.Quantity;
        order.TotalAmount += item.TotalPrice;
    }

    protected override Task BeforeUpdateAsync(OrderItem item, UpdateOrderItemDto dto, CancellationToken ct) =>
        RecalculateAsync(item, ct);

    protected override Task BeforePatchAsync(OrderItem item, PatchOrderItemDto dto, CancellationToken ct) =>
        RecalculateAsync(item, ct);

    protected override async Task BeforeDeleteAsync(OrderItem item, CancellationToken ct)
    {
        var order = await _orders.GetByIdAsync(item.OrderId, ct);
        if (order is not null)
            order.TotalAmount = Math.Max(0, order.TotalAmount - item.TotalPrice);
    }

    private async Task RecalculateAsync(OrderItem item, CancellationToken ct)
    {
        // Если товар заменили — цена берётся у нового товара; иначе остаётся историческая UnitPrice
        if (item.Product is null || item.Product.ProductId != item.ProductId)
        {
            var product = await _products.GetByIdAsync(item.ProductId, ct)
                ?? throw new InvalidOperationException($"Товар с Id {item.ProductId} не найден.");
            item.UnitPrice = product.Price;
        }

        var order = await _orders.GetByIdAsync(item.OrderId, ct)
            ?? throw new InvalidOperationException($"Заказ с Id {item.OrderId} не найден.");

        var oldTotal = item.TotalPrice;
        item.TotalPrice = item.UnitPrice * item.Quantity;
        order.TotalAmount += item.TotalPrice - oldTotal;
    }
}
