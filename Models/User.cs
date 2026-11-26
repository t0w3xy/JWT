namespace ShopApi.Models;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Email { get; set; } = "";
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public DateTime RegistrationDate { get; set; }
    public bool IsActive { get; set; } = true;

    public int RoleId { get; set; }
    public virtual Role Role { get; set; } = null!;

    public virtual Cart? Cart { get; set; }
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual ICollection<ProductReservation> Reservations { get; set; } = new List<ProductReservation>();
}
