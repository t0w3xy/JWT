using Microsoft.AspNetCore.Authorization;

namespace ShopApi.Auth;

/// <summary>Требование: действие разрешено владельцу ресурса или администратору.</summary>
public class OwnerOrAdminRequirement : IAuthorizationRequirement { }

/// <summary>Ресурс, у которого есть владелец (Id пользователя).</summary>
public interface IOwnedResource
{
    int OwnerId { get; }
}

/// <summary>Лёгкая обёртка «чей это ресурс» — контроллер передаёт Id владельца найденной записи.</summary>
public record OwnedResource(int OwnerId) : IOwnedResource;

/// <summary>
/// Собственный обработчик авторизации: AuthorizationHandler&lt;TRequirement, TResource&gt;.
/// Admin — доступно всё; остальные — только если sub из токена совпадает с владельцем ресурса.
/// Если ни одна ветка не вызвала Succeed, AuthorizeAsync вернёт Succeeded = false → контроллер отдаёт 403.
/// </summary>
public class OwnerOrAdminHandler : AuthorizationHandler<OwnerOrAdminRequirement, IOwnedResource>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, OwnerOrAdminRequirement requirement, IOwnedResource resource)
    {
        if (context.User.IsAdmin())
        {
            context.Succeed(requirement);
        }
        else if (context.User.GetUserId() is int userId && userId == resource.OwnerId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
