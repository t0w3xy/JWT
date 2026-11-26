using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Repositories;

public interface IProductRepository : IRepository<Product> { }

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    protected override IQueryable<Product> WithIncludes(IQueryable<Product> query) =>
        query.Include(p => p.Category);
}
