namespace ShopApi.Auth;

/// <summary>Имена ролей (значения Roles.RoleName в БД) и названия политик авторизации.</summary>
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";
}

public static class Policies
{
    /// <summary>Role-based: действие доступно только роли Admin.</summary>
    public const string AdminOnly = "AdminOnly";

    /// <summary>
    /// Resource-based: владелец ресурса или Admin. Проверяется императивно —
    /// IAuthorizationService.AuthorizeAsync(User, resource, Policies.OwnerOrAdmin),
    /// потому что ресурс (чей это заказ/профиль) известен только после его загрузки.
    /// Вешать как [Authorize(Policy = ...)] нельзя: на этапе атрибута ресурса ещё нет.
    /// </summary>
    public const string OwnerOrAdmin = "OwnerOrAdmin";
}
