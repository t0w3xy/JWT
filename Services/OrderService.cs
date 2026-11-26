using AutoMapper;
using ShopApi.Dtos;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public interface IOrderService : ICrudService<OrderDto, CreateOrderDto, UpdateOrderDto, PatchOrderDto>
{
    /// <summary>Заказы одного пользователя (новые сверху) + общее количество.</summary>
    Task<(List<OrderDto> Items, int TotalCount)> GetByUserAsync(int userId, int page, int pageSize, CancellationToken ct);
}

public class OrderService
    : CrudService<Order, OrderDto, CreateOrderDto, UpdateOrderDto, PatchOrderDto>, IOrderService
{
    private static readonly string[] Statuses = { "Pending", "Paid", "Shipped", "Delivered", "Cancelled" };

    private readonly IOrderRepository _orders;
    private readonly IUserRepository _users;
    private readonly IProductRepository _products;

    public OrderService(IOrderRepository repository, IUserRepository users,
        IProductRepository products, IMapper mapper) : base(repository, mapper)
    {
        _orders = repository;
        _users = users;
        _products = products;
    }

    public async Task<(List<OrderDto> Items, int TotalCount)> GetByUserAsync(
        int userId, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var entities = await _orders.GetByUserAsync(userId, page, pageSize, ct);
        var total = await _orders.CountByUserAsync(userId, ct);
        return (Mapper.Map<List<OrderDto>>(entities), total);
    }

    protected override async Task BeforeCreateAsync(Order order, CreateOrderDto dto, CancellationToken ct)
    {
        await EnsureUserExistsAsync(dto.UserId, ct);

        if (dto.Items.Count == 0)
            throw new InvalidOperationException("Заказ должен содержать хотя бы одну позицию.");

        // Цены берём из каталога, а не от клиента
        foreach (var line in dto.Items)
        {
            var product = await _products.GetByIdAsync(line.ProductId, ct)
                ?? throw new InvalidOperationException($"Товар с Id {line.ProductId} не найден.");

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.ProductId,
                Quantity = line.Quantity,
                UnitPrice = product.Price,
                TotalPrice = product.Price * line.Quantity
            });
        }

        order.TotalAmount = order.OrderItems.Sum(i => i.TotalPrice);
        order.OrderDate = DateTime.UtcNow;
        order.OrderStatus = "Pending";
        order.OrderNumber = string.IsNullOrWhiteSpace(dto.OrderNumber)
            ? $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}"
            : dto.OrderNumber;
    }

    protected override async Task BeforeUpdateAsync(Order order, UpdateOrderDto dto, CancellationToken ct)
    {
        await EnsureUserExistsAsync(order.UserId, ct);
        EnsureStatusValid(order.OrderStatus);
    }

    protected override async Task BeforePatchAsync(Order order, PatchOrderDto dto, CancellationToken ct)
    {
        if (dto.UserId is not null) await EnsureUserExistsAsync(order.UserId, ct);
        if (dto.OrderStatus is not null) EnsureStatusValid(order.OrderStatus);
    }

    private async Task EnsureUserExistsAsync(int userId, CancellationToken ct)
    {
        if (!await _users.ExistsAsync(userId, ct))
            throw new InvalidOperationException($"Пользователь с Id {userId} не найден.");
    }

    private static void EnsureStatusValid(string status)
    {
        if (!Statuses.Contains(status))
            throw new InvalidOperationException(
                $"Недопустимый статус «{status}». Допустимо: {string.Join(", ", Statuses)}.");
    }
}
