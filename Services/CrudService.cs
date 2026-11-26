using AutoMapper;
using ShopApi.Repositories;

namespace ShopApi.Services;

/// <summary>
/// Общий CRUD: Entity ⇄ DTO только через AutoMapper, сохранение через репозиторий.
/// Бизнес-правила конкретной сущности добавляются в хуках Before* (переопределяются в наследниках).
/// </summary>
public abstract class CrudService<TEntity, TDto, TCreate, TUpdate, TPatch>
    : ICrudService<TDto, TCreate, TUpdate, TPatch>
    where TEntity : class
    where TDto : class
{
    protected readonly IRepository<TEntity> Repository;
    protected readonly IMapper Mapper;

    protected CrudService(IRepository<TEntity> repository, IMapper mapper)
    {
        Repository = repository;
        Mapper = mapper;
    }

    public async Task<(List<TDto> Items, int TotalCount)> GetAllAsync(
        int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var entities = await Repository.GetPagedAsync(page, pageSize, ct);
        var total = await Repository.CountAsync(ct);
        return (Mapper.Map<List<TDto>>(entities), total);
    }

    public async Task<TDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        var entity = await Repository.GetByIdNoTrackingAsync(id, ct);
        return entity is null ? null : Mapper.Map<TDto>(entity);
    }

    public async Task<TDto> CreateAsync(TCreate dto, CancellationToken ct)
    {
        var entity = Mapper.Map<TEntity>(dto);
        await BeforeCreateAsync(entity, dto, ct);

        await Repository.AddAsync(entity, ct);
        await Repository.SaveChangesAsync(ct);

        return await LoadDtoAsync(Repository.GetId(entity), ct);
    }

    public async Task<TDto?> UpdateAsync(int id, TUpdate dto, CancellationToken ct)
    {
        var entity = await Repository.GetByIdAsync(id, ct);
        if (entity is null) return null;

        Mapper.Map(dto, entity);
        await BeforeUpdateAsync(entity, dto, ct);

        Repository.Update(entity);
        await Repository.SaveChangesAsync(ct);

        return await LoadDtoAsync(id, ct);
    }

    public async Task<TDto?> PatchAsync(int id, TPatch dto, CancellationToken ct)
    {
        var entity = await Repository.GetByIdAsync(id, ct);
        if (entity is null) return null;

        // Профиль копирует только непустые поля патча
        Mapper.Map(dto, entity);
        await BeforePatchAsync(entity, dto, ct);

        Repository.Update(entity);
        await Repository.SaveChangesAsync(ct);

        return await LoadDtoAsync(id, ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await Repository.GetByIdAsync(id, ct);
        if (entity is null) return false;

        await BeforeDeleteAsync(entity, ct);

        Repository.Remove(entity);
        await Repository.SaveChangesAsync(ct);
        return true;
    }

    // Перечитываем с Include, чтобы в ответе были заполнены вложенные связанные данные
    private async Task<TDto> LoadDtoAsync(int id, CancellationToken ct)
    {
        var saved = await Repository.GetByIdNoTrackingAsync(id, ct)
            ?? throw new InvalidOperationException("Не удалось загрузить сохранённую запись.");
        return Mapper.Map<TDto>(saved);
    }

    // Хуки бизнес-логики. Вызываются ДО сохранения.
    protected virtual Task BeforeCreateAsync(TEntity entity, TCreate dto, CancellationToken ct) => Task.CompletedTask;
    protected virtual Task BeforeUpdateAsync(TEntity entity, TUpdate dto, CancellationToken ct) => Task.CompletedTask;
    protected virtual Task BeforePatchAsync(TEntity entity, TPatch dto, CancellationToken ct) => Task.CompletedTask;
    protected virtual Task BeforeDeleteAsync(TEntity entity, CancellationToken ct) => Task.CompletedTask;
}
