namespace ShopApi.Options;

/// <summary>Настройки JWT из секции "Jwt" в appsettings.json (секретный ключ в проде — только из user-secrets / переменных окружения).</summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    /// <summary>Ключ подписи HMAC-SHA256, не короче 32 байт.</summary>
    public string Key { get; set; } = "";
    public int ExpiresMinutes { get; set; } = 60;
}
