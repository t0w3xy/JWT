using AutoMapper;
using Microsoft.AspNetCore.Identity;
using ShopApi.Auth;
using ShopApi.Dtos;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public enum LoginStatus { Success, InvalidCredentials, AccountDisabled }

public record LoginResult(LoginStatus Status, AuthResponseDto? Response = null);

public interface IAuthService
{
    /// <summary>Регистрация: всегда роль Customer. Логин/e-mail заняты → InvalidOperationException (400).</summary>
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct);

    Task<LoginResult> LoginAsync(LoginDto dto, CancellationToken ct);
}

public class AuthService : IAuthService
{
    // Пустой пользователь для «холостого» хеширования, когда логина нет в БД
    private static readonly User Dummy = new();

    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IPasswordHasher<User> _hasher;
    private readonly ITokenService _tokens;
    private readonly IMapper _mapper;

    public AuthService(IUserRepository users, IRoleRepository roles,
        IPasswordHasher<User> hasher, ITokenService tokens, IMapper mapper)
    {
        _users = users;
        _roles = roles;
        _hasher = hasher;
        _tokens = tokens;
        _mapper = mapper;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct)
    {
        var username = dto.Username.Trim();
        var email = dto.Email.Trim();

        if (await _users.UsernameExistsAsync(username, ct))
            throw new InvalidOperationException("Этот логин уже занят.");
        if (await _users.EmailExistsAsync(email, ct))
            throw new InvalidOperationException("Пользователь с таким e-mail уже зарегистрирован.");

        // Роль выбирает сервер, а не клиент: иначе любой мог бы зарегистрироваться администратором
        var role = await _roles.GetByNameAsync(AppRoles.Customer, ct)
            ?? throw new InvalidOperationException($"Роль «{AppRoles.Customer}» не найдена в БД (выполните сидинг).");

        var user = _mapper.Map<User>(dto);
        user.Username = username;
        user.Email = email;
        user.IsActive = true;
        user.RegistrationDate = DateTime.UtcNow;
        user.RoleId = role.RoleId;
        user.Role = role;
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        await _users.AddAsync(user, ct);
        await _users.SaveChangesAsync(ct);

        return BuildResponse(user);
    }

    public async Task<LoginResult> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var user = await _users.GetByUsernameAsync(dto.Username.Trim(), ct);

        if (user is null)
        {
            // Тратим столько же времени, как при реальной проверке, — чтобы по скорости ответа
            // нельзя было отличить «нет такого логина» от «неверный пароль».
            _hasher.HashPassword(Dummy, dto.Password);
            return new LoginResult(LoginStatus.InvalidCredentials);
        }

        PasswordVerificationResult verification;
        try
        {
            verification = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        }
        catch (FormatException)
        {
            // В БД лежит хеш не в формате Identity (например, остался от старой реализации)
            verification = PasswordVerificationResult.Failed;
        }

        if (verification == PasswordVerificationResult.Failed)
            return new LoginResult(LoginStatus.InvalidCredentials);

        // Состояние аккаунта сообщаем только тому, кто знает верный пароль
        if (!user.IsActive)
            return new LoginResult(LoginStatus.AccountDisabled);

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);
            await _users.SaveChangesAsync(ct);
        }

        return new LoginResult(LoginStatus.Success, BuildResponse(user));
    }

    private AuthResponseDto BuildResponse(User user)
    {
        var (token, expires) = _tokens.CreateToken(user);
        return new AuthResponseDto
        {
            AccessToken = token,
            ExpiresAtUtc = expires,
            User = _mapper.Map<UserDto>(user)
        };
    }
}
