using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Repositories;

public interface ICartRepository : IRepository<Cart>
{
    /// <summary>Есть ли уже корзина у пользователя (в БД UserId уникален). exceptCartId — не считать эту корзину.</summary>
    Task<bool> ExistsForUserAsync(int userId, int? exceptCartId, CancellationToken ct);
}

public class CartRepository : Repository<Cart>, ICartRepository
{
    public CartRepository(AppDbContext context) : base(context) { }

    protected override IQueryable<Cart> WithIncludes(IQueryable<Cart> query) =>
        query.Include(c => c.User)
             .Include(c => c.CartItems).ThenInclude(i => i.Product)
             .AsSplitQuery();

    public async Task<bool> ExistsForUserAsync(int userId, int? exceptCartId, CancellationToken ct) =>
        await Set.AnyAsync(c => c.UserId == userId && (exceptCartId == null || c.CartId != exceptCartId), ct);
}
