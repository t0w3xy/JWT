using System.Security.Claims;

namespace ShopApi.Auth;

/// <summary>
/// Имена claims внутри JWT. Используются короткие имена ("sub", "role", "name"), без автоматического
/// переименования в длинные URI (в Program.cs: MapInboundClaims = false), поэтому и при выдаче токена,
/// и при чтении принципала в обработчиках имена совпадают.
/// </summary>
public static class UserClaims
{
    public const string Id = "sub";
    public const string Name = "name";
    public const string Role = "role";

    public static int? GetUserId(this ClaimsPrincipal principal) =>
        int.TryParse(principal.FindFirstValue(Id), out var id) ? id : null;

    public static bool IsAdmin(this ClaimsPrincipal principal) => principal.IsInRole(AppRoles.Admin);
}
