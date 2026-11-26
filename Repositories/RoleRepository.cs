using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Repositories;

public interface IRoleRepository : IRepository<Role>
{
    Task<Role?> GetByNameAsync(string roleName, CancellationToken ct);
}

public class RoleRepository : Repository<Role>, IRoleRepository
{
    public RoleRepository(AppDbContext context) : base(context) { }

    public async Task<Role?> GetByNameAsync(string roleName, CancellationToken ct) =>
        await Set.FirstOrDefaultAsync(r => r.RoleName == roleName, ct);
}
