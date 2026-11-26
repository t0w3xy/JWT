using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<List<Order>> GetByUserAsync(int userId, int page, int pageSize, CancellationToken ct);
    Task<int> CountByUserAsync(int userId, CancellationToken ct);
}

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context) { }

    protected override IQueryable<Order> WithIncludes(IQueryable<Order> query) =>
        query.Include(o => o.User)
             .Include(o => o.OrderItems).ThenInclude(i => i.Product)
             .AsSplitQuery();

    public async Task<List<Order>> GetByUserAsync(int userId, int page, int pageSize, CancellationToken ct) =>
        await WithIncludes(Set.AsNoTracking())
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

    public async Task<int> CountByUserAsync(int userId, CancellationToken ct) =>
        await Set.CountAsync(o => o.UserId == userId, ct);
}
