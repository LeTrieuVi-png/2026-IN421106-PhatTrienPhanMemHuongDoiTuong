using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using EduHub.Application.CheckIns;
using Microsoft.Extensions.Configuration;

namespace EduHub.Infrastructure.Auth;

/// <summary>
/// Payload QR = base64url(json{eventId, issuedAt}) + "." + base64url(HMAC-SHA256).
/// Sống 15 phút. Ký bằng QrSettings:Secret (nếu không có thì dùng JwtSettings:Secret).
/// </summary>
public class QrTokenService(IConfiguration config, TimeProvider clock) : IQrTokenService
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);

    private record Body(Guid EventId, long IssuedAt);

    public QrPayload Generate(Guid eventId)
    {
        // 4.1: thời điểm tạo + JSON { eventId, issuedAt (giây Unix) }
        var issued = clock.GetUtcNow();
        var json = JsonSerializer.SerializeToUtf8Bytes(new Body(eventId, issued.ToUnixTimeSeconds()));

        // 4.2: body = base64url(JSON); chữ ký = HMAC-SHA256(secret, body)
        var body = Base64Url.EncodeToString(json);
        var payload = $"{body}.{Base64Url.EncodeToString(Sign(body))}";

        // 4.3
        return new QrPayload(payload, issued.UtcDateTime.Add(Lifetime));
    }

    public QrValidation Validate(string payload, out Guid eventId)
    {
        eventId = Guid.Empty;
        try
        {
            // 4.4: tách 2 phần, sai định dạng => Invalid
            var parts = payload.Split('.');
            if (parts.Length != 2) return QrValidation.Invalid;

            // 4.5: kiểm tra CHỮ KÝ trước khi tin bất cứ nội dung nào
            var signature = Base64Url.DecodeFromChars(parts[1]);
            if (!CryptographicOperations.FixedTimeEquals(Sign(parts[0]), signature))
                return QrValidation.Invalid;

            // 4.6: đọc eventId + issuedAt, kiểm tra hạn 15 phút
            var body = JsonSerializer.Deserialize<Body>(Base64Url.DecodeFromChars(parts[0]));
            if (body is null) return QrValidation.Invalid;

            eventId = body.EventId;
            var expiresAt = DateTimeOffset.FromUnixTimeSeconds(body.IssuedAt).Add(Lifetime);
            return clock.GetUtcNow() > expiresAt ? QrValidation.Expired : QrValidation.Valid;
        }
        catch (Exception ex) when (ex is FormatException or JsonException or ArgumentException)
        {
            return QrValidation.Invalid;   // payload rác không được làm sập API
        }
    }

    private byte[] Sign(string data)
    {
        var secret = config["QrSettings:Secret"] ?? config["JwtSettings:Secret"]
            ?? throw new InvalidOperationException("Thiếu secret để ký QR.");
        return HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(data));
    }
}