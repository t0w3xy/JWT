using Microsoft.AspNetCore.Authorization;
using ShopApi.Auth;
using ShopApi.Dtos;
using ShopApi.Services;

namespace ShopApi.Controllers;

// /api/roles
[Authorize(Policy = Policies.AdminOnly)]
public class RolesController : CrudController<RoleDto, CreateRoleDto, UpdateRoleDto, PatchRoleDto>
{
    public RolesController(IRoleService service) : base(service) { }
}
