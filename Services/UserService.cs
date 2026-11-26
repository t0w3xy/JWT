using AutoMapper;
using Microsoft.AspNetCore.Identity;
using ShopApi.Dtos;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public interface IUserService : ICrudService<UserDto, CreateUserDto, UpdateUserDto, PatchUserDto> { }

public class UserService
    : CrudService<User, UserDto, CreateUserDto, UpdateUserDto, PatchUserDto>, IUserService
{
    private readonly IRoleRepository _roles;
    private readonly IPasswordHasher<User> _hasher;

    public UserService(IUserRepository repository, IRoleRepository roles,
        IPasswordHasher<User> hasher, IMapper mapper)
        : base(repository, mapper)
    {
        _roles = roles;
        _hasher = hasher;
    }

    protected override async Task BeforeCreateAsync(User user, CreateUserDto dto, CancellationToken ct)
    {
        await EnsureRoleExistsAsync(dto.RoleId, ct);
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);
        user.RegistrationDate = DateTime.UtcNow;
    }

    protected override Task BeforeUpdateAsync(User user, UpdateUserDto dto, CancellationToken ct) =>
        EnsureRoleExistsAsync(dto.RoleId, ct);

    protected override async Task BeforePatchAsync(User user, PatchUserDto dto, CancellationToken ct)
    {
        if (dto.RoleId is int roleId) await EnsureRoleExistsAsync(roleId, ct);
        if (dto.Password is not null) user.PasswordHash = _hasher.HashPassword(user, dto.Password);
    }

    private async Task EnsureRoleExistsAsync(int roleId, CancellationToken ct)
    {
        if (!await _roles.ExistsAsync(roleId, ct))
            throw new InvalidOperationException($"Роль с Id {roleId} не найдена.");
    }
}
