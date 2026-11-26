using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Repositories;

/// <summary>
/// Базовая реализация для всех сущностей. Имя первичного ключа (RoleId, ProductId...)
/// берётся из модели EF, поэтому один класс обслуживает все таблицы.
/// Единственный слой, которому разрешено видеть AppDbContext.
/// </summary>
public abstract class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<T> Set;

    private readonly string _keyName;
    private readonly Expression<Func<T, int>> _keySelector;
    private readonly Func<T, int> _keyGetter;

    protected Repository(AppDbContext context)
    {
        Context = context;
        Set = context.Set<T>();

        _keyName = context.Model.FindEntityType(typeof(T))!
            .FindPrimaryKey()!.Properties[0].Name;

        var p = Expression.Parameter(typeof(T), "e");
        _keySelector = Expression.Lambda<Func<T, int>>(Expression.Property(p, _keyName), p);
        _keyGetter = _keySelector.Compile();
    }

    /// <summary>Наследники добавляют Include для связанных данных.</summary>
    protected virtual IQueryable<T> WithIncludes(IQueryable<T> query) => query;

    // e => e.<Key> == id  (id берётся из замыкания, значит EF параметризует запрос)
    private Expression<Func<T, bool>> ById(int id)
    {
        var p = Expression.Parameter(typeof(T), "e");
        Expression<Func<int>> idRef = () => id;
        return Expression.Lambda<Func<T, bool>>(
            Expression.Equal(Expression.Property(p, _keyName), idRef.Body), p);
    }

    public async Task<List<T>> GetPagedAsync(int page, int pageSize, CancellationToken ct) =>
        await WithIncludes(Set.AsNoTracking())
            .OrderBy(_keySelector)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

    public async Task<int> CountAsync(CancellationToken ct) =>
        await Set.CountAsync(ct);

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct) =>
        await WithIncludes(Set).FirstOrDefaultAsync(ById(id), ct);

    public async Task<T?> GetByIdNoTrackingAsync(int id, CancellationToken ct) =>
        await WithIncludes(Set.AsNoTracking()).FirstOrDefaultAsync(ById(id), ct);

    public async Task<bool> ExistsAsync(int id, CancellationToken ct) =>
        await Set.AnyAsync(ById(id), ct);

    public int GetId(T entity) => _keyGetter(entity);

    public async Task AddAsync(T entity, CancellationToken ct) =>
        await Set.AddAsync(entity, ct);

    public void Update(T entity)
    {
        // Сущность, полученная через GetByIdAsync, уже отслеживается контекстом —
        // EF сам найдёт изменённые поля. Set.Update нужен только для «отсоединённых» объектов
        // (иначе EF пометил бы Modified весь граф связанных сущностей).
        if (Context.Entry(entity).State == EntityState.Detached)
            Set.Update(entity);
    }

    public void Remove(T entity) => Set.Remove(entity);

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await Context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException(
                "Данные были изменены другим запросом. Повторите операцию.");
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException(
                "Не удалось сохранить изменения: нарушено ограничение базы данных " +
                "(дублирующееся значение, несуществующая связанная запись или есть зависимые записи).");
        }
    }
}
