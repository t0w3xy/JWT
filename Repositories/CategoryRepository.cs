using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Repositories;

public interface ICategoryRepository : IRepository<Category> { }

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    protected override IQueryable<Category> WithIncludes(IQueryable<Category> query) =>
        query.Include(c => c.ParentCategory);
}
