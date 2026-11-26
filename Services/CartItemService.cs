using AutoMapper;
using ShopApi.Dtos;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public interface ICartItemService : ICrudService<CartItemDto, CreateCartItemDto, UpdateCartItemDto, PatchCartItemDto> { }

public class CartItemService
    : CrudService<CartItem, CartItemDto, CreateCartItemDto, UpdateCartItemDto, PatchCartItemDto>, ICartItemService
{
    private readonly ICartItemRepository _items;
    private readonly ICartRepository _carts;
    private readonly IProductRepository _products;

    public CartItemService(ICartItemRepository repository, ICartRepository carts,
        IProductRepository products, IMapper mapper) : base(repository, mapper)
    {
        _items = repository;
        _carts = carts;
        _products = products;
    }

    protected override async Task BeforeCreateAsync(CartItem item, CreateCartItemDto dto, CancellationToken ct)
    {
        await ValidateAsync(item, null, ct);
        item.AddedAt = DateTime.UtcNow;
    }

    protected override Task BeforeUpdateAsync(CartItem item, UpdateCartItemDto dto, CancellationToken ct) =>
        ValidateAsync(item, item.CartItemId, ct);

    protected override Task BeforePatchAsync(CartItem item, PatchCartItemDto dto, CancellationToken ct) =>
        ValidateAsync(item, item.CartItemId, ct);

    private async Task ValidateAsync(CartItem item, int? itemId, CancellationToken ct)
    {
        if (!await _carts.ExistsAsync(item.CartId, ct))
            throw new InvalidOperationException($"Корзина с Id {item.CartId} не найдена.");

        var product = await _products.GetByIdNoTrackingAsync(item.ProductId, ct)
            ?? throw new InvalidOperationException($"Товар с Id {item.ProductId} не найден.");

        if (!product.IsAvailable)
            throw new InvalidOperationException($"Товар «{product.ProductName}» недоступен для заказа.");

        if (await _items.PairExistsAsync(item.CartId, item.ProductId, itemId, ct))
            throw new InvalidOperationException("Этот товар уже есть в корзине — измените количество в существующей позиции.");
    }
}
