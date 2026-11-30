using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class RefreshTokenTests
{
    private static (LoginCommandHandler login, RefreshCommandHandler refresh, InMemoryRefreshTokenStore store, ManualClock clock, Account member) CreateSut()
    {
        var member = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(x => x.FindByEmailAsync(member.Email, It.IsAny<CancellationToken>())).ReturnsAsync(member);
        accounts.Setup(x => x.FindByIdAsync(member.Id, It.IsAny<CancellationToken>())).ReturnsAsync(member);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(x => x.Verify(It.IsAny<string>(), member.PasswordHash)).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.Setup(x => x.ExpiresInSeconds).Returns(3600);
        tokens.Setup(x => x.RefreshTokenDays).Returns(7);
        tokens.Setup(x => x.GenerateAccessToken(member)).Returns(() => $"jwt-{Guid.NewGuid()}");

        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));

        var login = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);
        var refresh = new RefreshCommandHandler(accounts.Object, tokens.Object, store, clock);
        return (login, refresh, store, clock, member);
    }

    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewPairAndRevokesOld()
    {
        var (login, refresh, store, clock, member) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(member.Email, "Secret123"));

        clock.Advance(TimeSpan.FromMinutes(10));
        var renewed = await refresh.HandleAsync(new RefreshCommand(initial.RefreshToken));

        Assert.NotEqual(initial.RefreshToken, renewed.RefreshToken);
        var oldStored = await store.FindByHashAsync(RefreshTokens.Hash(initial.RefreshToken));
        Assert.NotNull(oldStored);
        Assert.True(oldStored.IsRevoked);
    }

    [Fact]
    public async Task Refresh_ReusingOldToken_RevokesWholeSession()
    {
        var (login, refresh, _, clock, member) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(member.Email, "Secret123"));

        clock.Advance(TimeSpan.FromMinutes(5));
        var renewed = await refresh.HandleAsync(new RefreshCommand(initial.RefreshToken));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            refresh.HandleAsync(new RefreshCommand(initial.RefreshToken)));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            refresh.HandleAsync(new RefreshCommand(renewed.RefreshToken)));
    }

    [Fact]
    public async Task Refresh_AfterExpiry_IsRejected()
    {
        var (login, refresh, _, clock, member) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(member.Email, "Secret123"));

        clock.Advance(TimeSpan.FromDays(8));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            refresh.HandleAsync(new RefreshCommand(initial.RefreshToken)));
    }
}