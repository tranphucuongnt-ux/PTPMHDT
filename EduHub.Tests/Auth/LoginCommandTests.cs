using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class LoginCommandTests
{
    [Fact]
    public async Task Login_WithCorrectPassword_ReturnsToken()
    {
        var member = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(x => x.FindByEmailAsync(member.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(member);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(x => x.Verify("Secret123", member.PasswordHash)).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.Setup(x => x.ExpiresInSeconds).Returns(3600);
        tokens.Setup(x => x.RefreshTokenDays).Returns(7);
        tokens.Setup(x => x.GenerateAccessToken(member)).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);

        var result = await handler.HandleAsync(new LoginCommand(member.Email, "Secret123"));

        Assert.Equal("jwt-token", result.AccessToken);
        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));
        Assert.Equal(3600, result.ExpiresIn);
        Assert.Single(store.Tokens);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ThrowsUnauthorized()
    {
        var member = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(x => x.FindByEmailAsync(member.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(member);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(x => x.Verify(It.IsAny<string>(), member.PasswordHash)).Returns(false);

        var tokens = new Mock<ITokenService>();
        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.HandleAsync(new LoginCommand(member.Email, "wrong-password")));
        Assert.Empty(store.Tokens);
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var hasher = new Argon2PasswordHasher();

        var hash1 = hasher.Hash("Secret123");
        var hash2 = hasher.Hash("Secret123");

        Assert.True(hasher.Verify("Secret123", hash1));
        Assert.False(hasher.Verify("WrongPassword", hash1));
        Assert.NotEqual(hash1, hash2);
    }
}