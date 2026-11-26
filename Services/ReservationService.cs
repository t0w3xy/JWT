using AutoMapper;
using ShopApi.Dtos;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public interface IReservationService
{
    Task<(List<ReservationDto> Items, int TotalCount)> GetAllAsync(int page, int pageSize, CancellationToken ct);
    Task<ReservationDto?> GetByIdAsync(int id, CancellationToken ct);

    /// <summary>Резервирует товар. Нарушение условия → InvalidOperationException (контроллер ответит 400).</summary>
    Task<ReservationDto> ReserveAsync(CreateReservationDto dto, CancellationToken ct);

    /// <summary>Снимает резерв. Нет активной записи → null (контроллер ответит 404).</summary>
    Task<ReservationDto?> ReleaseAsync(int reservationId, CancellationToken ct);
}

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservations;
    private readonly IProductRepository _products;
    private readonly IUserRepository _users;
    private readonly IMapper _mapper;

    public ReservationService(IReservationRepository reservations, IProductRepository products,
        IUserRepository users, IMapper mapper)
    {
        _reservations = reservations;
        _products = products;
        _users = users;
        _mapper = mapper;
    }

    public async Task<(List<ReservationDto> Items, int TotalCount)> GetAllAsync(
        int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var items = await _reservations.GetPagedAsync(page, pageSize, ct);
        var total = await _reservations.CountAsync(ct);
        return (_mapper.Map<List<ReservationDto>>(items), total);
    }

    public async Task<ReservationDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        var reservation = await _reservations.GetByIdNoTrackingAsync(id, ct);
        return reservation is null ? null : _mapper.Map<ReservationDto>(reservation);
    }

    public async Task<ReservationDto> ReserveAsync(CreateReservationDto dto, CancellationToken ct)
    {
        if (dto.Quantity <= 0)
            throw new InvalidOperationException("Количество для резерва должно быть больше нуля.");

        var product = await _products.GetByIdAsync(dto.ProductId, ct)
            ?? throw new InvalidOperationException($"Товар с Id {dto.ProductId} не найден.");

        if (!await _users.ExistsAsync(dto.UserId, ct))
            throw new InvalidOperationException($"Пользователь с Id {dto.UserId} не найден.");

        if (!product.IsAvailable)
            throw new InvalidOperationException($"Товар «{product.ProductName}» недоступен для резервирования.");

        if (product.StockQuantity < dto.Quantity)
            throw new InvalidOperationException(
                $"Недостаточно товара «{product.ProductName}» на складе: доступно {product.StockQuantity}, запрошено {dto.Quantity}.");

        // 1) меняем первую сущность — остаток товара
        product.StockQuantity -= dto.Quantity;

        // 2) создаём вторую — запись о событии (кто / что / когда)
        var reservation = new ProductReservation
        {
            ProductId = product.ProductId,
            UserId = dto.UserId,
            Quantity = dto.Quantity,
            ReservedAt = DateTime.UtcNow
        };
        await _reservations.AddAsync(reservation, ct);

        // Product и ProductReservation отслеживаются одним (Scoped) DbContext,
        // поэтому единственный SaveChangesAsync сохраняет оба изменения вместе.
        await _reservations.SaveChangesAsync(ct);

        var saved = await _reservations.GetByIdNoTrackingAsync(reservation.ReservationId, ct)
            ?? throw new InvalidOperationException("Не удалось загрузить созданную запись резерва.");
        return _mapper.Map<ReservationDto>(saved);
    }

    public async Task<ReservationDto?> ReleaseAsync(int reservationId, CancellationToken ct)
    {
        // Только активная запись: уже снятая или несуществующая → null → 404
        var reservation = await _reservations.GetActiveByIdAsync(reservationId, ct);
        if (reservation is null) return null;

        // 1) возвращаем ресурс на склад
        reservation.Product.StockQuantity += reservation.Quantity;

        // 2) закрываем запись о событии
        reservation.ReleasedAt = DateTime.UtcNow;

        // Один SaveChangesAsync на обе сущности
        await _reservations.SaveChangesAsync(ct);

        var saved = await _reservations.GetByIdNoTrackingAsync(reservationId, ct)
            ?? throw new InvalidOperationException("Не удалось загрузить запись резерва.");
        return _mapper.Map<ReservationDto>(saved);
    }
}
