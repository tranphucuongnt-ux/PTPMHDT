using EduHub.Application.Abstractions;

namespace EduHub.Application.Auth;

public record RefreshCommand(string RefreshToken);

/// <summary>Đổi refresh token lấy cặp token mới (xoay vòng) hoặc đăng xuất (thu hồi).</summary>
public class RefreshCommandHandler(
    IAccountRepository accounts,
    ITokenService tokens,
    IRefreshTokenStore store,
    TimeProvider clock)
{
    public async Task<LoginResult> HandleAsync(RefreshCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.RefreshToken))
            throw new UnauthorizedAccessException("Refresh token không hợp lệ.");

        var stored = await store.FindByHashAsync(RefreshTokens.Hash(command.RefreshToken), ct)
            ?? throw new UnauthorizedAccessException("Refresh token không tồn tại.");

        var now = clock.GetUtcNow().UtcDateTime;

        if (stored.IsRevoked)
        {
            await store.RevokeAllAsync(stored.UserId, now, ct);
            await store.SaveChangesAsync(ct);
            throw new UnauthorizedAccessException("Refresh token đã bị thu hồi.");
        }

        if (stored.IsExpired(now))
            throw new UnauthorizedAccessException("Refresh token đã hết hạn.");

        var account = await accounts.FindByIdAsync(stored.UserId, ct)
            ?? throw new UnauthorizedAccessException("Tài khoản không tồn tại.");

        stored.Revoke(now);
        return await LoginCommandHandler.IssueAsync(account, tokens, store, clock, ct);
    }

    public async Task LogoutAsync(RefreshCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.RefreshToken))
            return;

        var stored = await store.FindByHashAsync(RefreshTokens.Hash(command.RefreshToken), ct);
        if (stored is null || stored.IsRevoked)
            return;

        stored.Revoke(clock.GetUtcNow().UtcDateTime);
        await store.SaveChangesAsync(ct);
    }
}