namespace ShopApi.Services;

// Service ничего не знает про HTTP — ни ActionResult, ни статус-кодов.
//  - «не найдено» выражается через null / false (404 решает Controller);
//  - нарушение бизнес-правила — InvalidOperationException с понятным текстом (400 решает Controller).
public interface ICrudService<TDto, TCreate, TUpdate, TPatch> where TDto : class
{
    Task<(List<TDto> Items, int TotalCount)> GetAllAsync(int page, int pageSize, CancellationToken ct);
    Task<TDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<TDto> CreateAsync(TCreate dto, CancellationToken ct);
    Task<TDto?> UpdateAsync(int id, TUpdate dto, CancellationToken ct);
    Task<TDto?> PatchAsync(int id, TPatch dto, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
