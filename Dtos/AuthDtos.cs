using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

public class RegisterDto
{
    [Required, StringLength(50, MinimumLength = 3)] public string Username { get; set; } = "";
    [Required, MinLength(6), StringLength(100)] public string Password { get; set; } = "";
    [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = "";
    [StringLength(50)] public string? FirstName { get; set; }
    [StringLength(50)] public string? LastName { get; set; }
    [StringLength(20)] public string? Phone { get; set; }
}

public class LoginDto
{
    [Required] public string Username { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public class AuthResponseDto
{
    public string AccessToken { get; set; } = "";
    public string TokenType { get; set; } = "Bearer";
    public DateTime ExpiresAtUtc { get; set; }
    public UserDto User { get; set; } = null!;
}
