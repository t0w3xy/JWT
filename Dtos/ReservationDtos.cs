using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

// чтение: кто / что / когда
public class ReservationDto : IHasId
{
    public int Id { get; set; }
    public ProductShortDto Product { get; set; } = null!;
    public UserShortDto User { get; set; } = null!;
    public int Quantity { get; set; }
    public DateTime ReservedAt { get; set; }
    public DateTime? ReleasedAt { get; set; }
    public bool IsActive { get; set; }
}

// запись: резервирование
public class CreateReservationDto
{
    public int ProductId { get; set; }
    public int UserId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
}
