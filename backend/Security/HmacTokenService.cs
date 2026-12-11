using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using backend.Models;

namespace backend.Security;

public interface ITokenService
{
    string IssueToken(User user);
    ClaimsPrincipal? ValidateToken(string token, string schemeName);
}

public class HmacTokenService(IConfiguration configuration) : ITokenService
{
    private byte[] GetSigningKey()
    {
        var raw = configuration["Auth:SigningKey"]
            ?? Environment.GetEnvironmentVariable("AUTH__SIGNINGKEY")
            ?? "taskcontrol-kgeu-2026-local-dev-signing-key";
        return Encoding.UTF8.GetBytes(raw);
    }

    public string IssueToken(User user)
    {
        var payloadObj = new TokenPayload(
            Sub: user.Id,
            Email: user.Email,
            Name: user.FullName,
            Role: user.Role,
            Exp: DateTimeOffset.UtcNow.AddHours(12).ToUnixTimeSeconds());

        var json = JsonSerializer.Serialize(payloadObj);
        var payloadB64 = Base64UrlEncode(Encoding.UTF8.GetBytes(json));
        var sigB64 = Base64UrlEncode(Sign(payloadB64));
        return $"{payloadB64}.{sigB64}";
    }

    public ClaimsPrincipal? ValidateToken(string token, string schemeName)
    {
        var parts = token.Split('.');
        if (parts.Length != 2)
        {
            return null;
        }

        var expectedSig = Sign(parts[0]);
        byte[] actualSig;
        try
        {
            actualSig = Base64UrlDecode(parts[1]);
        }
        catch
        {
            return null;
        }

        if (expectedSig.Length != actualSig.Length ||
            !CryptographicOperations.FixedTimeEquals(expectedSig, actualSig))
        {
            return null;
        }

        try
        {
            var payloadBytes = Base64UrlDecode(parts[0]);
            var payload = JsonSerializer.Deserialize<TokenPayload>(payloadBytes);
            if (payload is null || payload.Exp < DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            {
                return null;
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, payload.Sub.ToString()),
                new Claim(ClaimTypes.Email, payload.Email),
                new Claim(ClaimTypes.Name, payload.Name),
                new Claim(ClaimTypes.Role, payload.Role)
            };

            return new ClaimsPrincipal(new ClaimsIdentity(claims, schemeName));
        }
        catch
        {
            return null;
        }
    }

    private byte[] Sign(string data)
    {
        using var hmac = new HMACSHA256(GetSigningKey());
        return hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] Base64UrlDecode(string str)
    {
        var s = str.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
        }
        return Convert.FromBase64String(s);
    }

    private sealed record TokenPayload(int Sub, string Email, string Name, string Role, long Exp);
}
