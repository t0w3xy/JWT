namespace ShopApi.Repositories;

/// <summary>
/// Общий набор операций доступа к данным. Только работа с хранилищем —
/// никакой бизнес-логики и никаких DTO.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<List<T>> GetPagedAsync(int page, int pageSize, CancellationToken ct);
    Task<int> CountAsync(CancellationToken ct);

    /// <summary>С отслеживанием изменений — для сценариев, где сущность будет меняться.</summary>
    Task<T?> GetByIdAsync(int id, CancellationToken ct);

    /// <summary>Без отслеживания — для чтения и построения ответа (всегда свежие данные из БД).</summary>
    Task<T?> GetByIdNoTrackingAsync(int id, CancellationToken ct);

    Task<bool> ExistsAsync(int id, CancellationToken ct);
    int GetId(T entity);

    Task AddAsync(T entity, CancellationToken ct);
    void Update(T entity);
    void Remove(T entity);

    /// <summary>
    /// Единственная точка сохранения. Ошибки БД превращаются в InvalidOperationException
    /// с понятным текстом, чтобы вышестоящие слои не зависели от EF и отвечали 400, а не 500.
    /// </summary>
    Task SaveChangesAsync(CancellationToken ct);
}
