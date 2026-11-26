using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Repositories;

public interface IOrderItemRepository : IRepository<OrderItem> { }

public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository
{
    public OrderItemRepository(AppDbContext context) : base(context) { }

    protected override IQueryable<OrderItem> WithIncludes(IQueryable<OrderItem> query) =>
        query.Include(i => i.Product);
}
