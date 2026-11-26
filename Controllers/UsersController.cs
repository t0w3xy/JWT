using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Auth;
using ShopApi.Dtos;
using ShopApi.Services;

namespace ShopApi.Controllers;

// /api/users
//  список, создание, удаление — только Admin (role-based policy);
//  чтение / изменение конкретного пользователя — владелец профиля или Admin (resource-based policy).
[Authorize]
public class UsersController : CrudController<UserDto, CreateUserDto, UpdateUserDto, PatchUserDto>
{
    private readonly IUserService _users;
    private readonly IAuthorizationService _authorization;

    public UsersController(IUserService service, IAuthorizationService authorization) : base(service)
    {
        _users = service;
        _authorization = authorization;
    }

    // Ресурс «профиль пользователя {id}» принадлежит самому пользователю {id}
    private async Task<bool> CanAccessAsync(int userId) =>
        (await _authorization.AuthorizeAsync(User, new OwnedResource(userId), Policies.OwnerOrAdmin)).Succeeded;

    [Authorize(Policy = Policies.AdminOnly)]
    public override Task<ActionResult<List<UserDto>>> GetAll(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default) =>
        base.GetAll(page, pageSize, cancellationToken);

    public override async Task<ActionResult<UserDto>> GetById(int id, CancellationToken cancellationToken)
    {
        if (!await CanAccessAsync(id)) return Forbid();
        return await base.GetById(id, cancellationToken);
    }

    [Authorize(Policy = Policies.AdminOnly)]
    public override Task<ActionResult<UserDto>> Create(CreateUserDto dto, CancellationToken cancellationToken) =>
        base.Create(dto, cancellationToken);

    public override async Task<ActionResult<UserDto>> Update(int id, UpdateUserDto dto, CancellationToken cancellationToken)
    {
        if (!await CanAccessAsync(id)) return Forbid();

        // Обычный пользователь правит свой профиль, но не роль и не флаг активности (иначе — повышение прав)
        if (!User.IsAdmin())
        {
            var current = await _users.GetByIdAsync(id, cancellationToken);
            if (current is null) return NotFound();
            if (dto.RoleId != current.Role.Id || dto.IsActive != current.IsActive) return Forbid();
        }

        return await base.Update(id, dto, cancellationToken);
    }

    public override async Task<ActionResult<UserDto>> Patch(int id, PatchUserDto dto, CancellationToken cancellationToken)
    {
        if (!await CanAccessAsync(id)) return Forbid();
        if (!User.IsAdmin() && (dto.RoleId is not null || dto.IsActive is not null)) return Forbid();

        return await base.Patch(id, dto, cancellationToken);
    }

    [Authorize(Policy = Policies.AdminOnly)]
    public override Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        base.Delete(id, cancellationToken);
}
