using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

public class UserShortDto
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
}

// чтение (с вложенной ролью, без PasswordHash)
public class UserDto : IHasId
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public DateTime RegistrationDate { get; set; }
    public bool IsActive { get; set; }
    public RoleDto Role { get; set; } = null!;
}

public class CreateUserDto
{
    [Required, StringLength(50)] public string Username { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";
    [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = "";
    [StringLength(50)] public string? FirstName { get; set; }
    [StringLength(50)] public string? LastName { get; set; }
    [StringLength(20)] public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
    public int RoleId { get; set; }
}

// пароль меняется через PATCH
public class UpdateUserDto
{
    [Required, StringLength(50)] public string Username { get; set; } = "";
    [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = "";
    [StringLength(50)] public string? FirstName { get; set; }
    [StringLength(50)] public string? LastName { get; set; }
    [StringLength(20)] public string? Phone { get; set; }
    public bool IsActive { get; set; }
    public int RoleId { get; set; }
}

public class PatchUserDto
{
    [StringLength(50)] public string? Username { get; set; }
    [MinLength(6)] public string? Password { get; set; }
    [EmailAddress, StringLength(100)] public string? Email { get; set; }
    [StringLength(50)] public string? FirstName { get; set; }
    [StringLength(50)] public string? LastName { get; set; }
    [StringLength(20)] public string? Phone { get; set; }
    public bool? IsActive { get; set; }
    public int? RoleId { get; set; }
}
