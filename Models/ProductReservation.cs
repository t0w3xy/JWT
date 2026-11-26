namespace ShopApi.Models;

/// <summary>
/// Факт резервирования: КТО (User) зарезервировал ЧТО (Product, Quantity) и КОГДА (ReservedAt).
/// Запись «активна», пока ReleasedAt == null. Отмена резерва проставляет ReleasedAt.
/// </summary>
public class ProductReservation
{
    public int ReservationId { get; set; }
    public int Quantity { get; set; }
    public DateTime ReservedAt { get; set; }
    public DateTime? ReleasedAt { get; set; }

    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;
}
