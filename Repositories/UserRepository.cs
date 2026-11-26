using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Repositories;

public interface IUserRepository : IRepository<User>
{
    /// <summary>Пользователь по логину (с ролью, с отслеживанием). Регистр не важен — как в БД.</summary>
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct);
    Task<bool> UsernameExistsAsync(string username, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
}

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    protected override IQueryable<User> WithIncludes(IQueryable<User> query) =>
        query.Include(u => u.Role);

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken ct) =>
        await WithIncludes(Set).FirstOrDefaultAsync(u => u.Username == username, ct);

    public async Task<bool> UsernameExistsAsync(string username, CancellationToken ct) =>
        await Set.AnyAsync(u => u.Username == username, ct);

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct) =>
        await Set.AnyAsync(u => u.Email == email, ct);
}
