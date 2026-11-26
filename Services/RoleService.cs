using AutoMapper;
using ShopApi.Dtos;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public interface IRoleService : ICrudService<RoleDto, CreateRoleDto, UpdateRoleDto, PatchRoleDto> { }

public class RoleService
    : CrudService<Role, RoleDto, CreateRoleDto, UpdateRoleDto, PatchRoleDto>, IRoleService
{
    public RoleService(IRoleRepository repository, IMapper mapper) : base(repository, mapper) { }
}
