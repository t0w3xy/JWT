using AutoMapper;
using ShopApi.Dtos;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public interface ICartService : ICrudService<CartDto, CreateCartDto, UpdateCartDto, PatchCartDto> { }

public class CartService
    : CrudService<Cart, CartDto, CreateCartDto, UpdateCartDto, PatchCartDto>, ICartService
{
    private readonly ICartRepository _carts;
    private readonly IUserRepository _users;

    public CartService(ICartRepository repository, IUserRepository users, IMapper mapper)
        : base(repository, mapper)
    {
        _carts = repository;
        _users = users;
    }

    protected override async Task BeforeCreateAsync(Cart cart, CreateCartDto dto, CancellationToken ct)
    {
        await ValidateUserAsync(cart.UserId, null, ct);
        cart.CreatedAt = cart.UpdatedAt = DateTime.UtcNow;
    }

    protected override async Task BeforeUpdateAsync(Cart cart, UpdateCartDto dto, CancellationToken ct)
    {
        await ValidateUserAsync(cart.UserId, cart.CartId, ct);
        cart.UpdatedAt = DateTime.UtcNow;
    }

    protected override async Task BeforePatchAsync(Cart cart, PatchCartDto dto, CancellationToken ct)
    {
        if (dto.UserId is not null) await ValidateUserAsync(cart.UserId, cart.CartId, ct);
        cart.UpdatedAt = DateTime.UtcNow;
    }

    private async Task ValidateUserAsync(int userId, int? cartId, CancellationToken ct)
    {
        if (!await _users.ExistsAsync(userId, ct))
            throw new InvalidOperationException($"Пользователь с Id {userId} не найден.");

        if (await _carts.ExistsForUserAsync(userId, cartId, ct))
            throw new InvalidOperationException($"У пользователя с Id {userId} уже есть корзина.");
    }
}
