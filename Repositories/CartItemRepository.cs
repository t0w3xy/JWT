using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Repositories;

public interface ICartItemRepository : IRepository<CartItem>
{
    /// <summary>Есть ли в корзине уже такой товар (пара CartId+ProductId уникальна).</summary>
    Task<bool> PairExistsAsync(int cartId, int productId, int? exceptItemId, CancellationToken ct);
}

public class CartItemRepository : Repository<CartItem>, ICartItemRepository
{
    public CartItemRepository(AppDbContext context) : base(context) { }

    protected override IQueryable<CartItem> WithIncludes(IQueryable<CartItem> query) =>
        query.Include(i => i.Product);

    public async Task<bool> PairExistsAsync(int cartId, int productId, int? exceptItemId, CancellationToken ct) =>
        await Set.AnyAsync(i => i.CartId == cartId && i.ProductId == productId
                                && (exceptItemId == null || i.CartItemId != exceptItemId), ct);
}
