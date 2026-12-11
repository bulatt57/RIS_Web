namespace backend.Auth;

/// <summary>
/// Параметры выпуска и проверки JWT-токенов (ключ подписи хранится в user-secrets / env, не в Git).
/// </summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "TaskControl";
    public string Audience { get; set; } = "TaskControlClient";
    public string SigningKey { get; set; } = string.Empty;
    public int ExpiresMinutes { get; set; } = 480;
}
