using EduHub.Application.CheckIns;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace EduHub.Tests.CheckIns;

public class QrTokenServiceTests
{
    private readonly ManualClock _clock = new(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));

    private QrTokenService CreateService()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["QrSettings:Secret"] = "EduHub-Test-QR-Secret-Key-At-Least-32-Bytes!"
            })
            .Build();
        return new QrTokenService(config, _clock);
    }

    [Fact]
    public void Validate_FreshToken_IsValidAndReturnsEventId()
    {
        var sut = CreateService();
        var eventId = Guid.NewGuid();

        var qr = sut.Generate(eventId);
        var status = sut.Validate(qr.Payload, out var parsedEventId);

        Assert.Equal(QrValidation.Valid, status);
        Assert.Equal(eventId, parsedEventId);
    }

    [Fact]
    public void Validate_After15Minutes_IsExpired()
    {
        var sut = CreateService();
        var eventId = Guid.NewGuid();
        var qr = sut.Generate(eventId);

        _clock.Advance(TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(1));
        var status = sut.Validate(qr.Payload, out _);

        Assert.Equal(QrValidation.Expired, status);
    }

    [Fact]
    public void Validate_TamperedBody_IsInvalid()
    {
        var sut = CreateService();
        var qr1 = sut.Generate(Guid.NewGuid());
        var qr2 = sut.Generate(Guid.NewGuid());

        var tampered = $"{qr1.Payload.Split('.')[0]}.{qr2.Payload.Split('.')[1]}";
        var status = sut.Validate(tampered, out var parsedEventId);

        Assert.Equal(QrValidation.Invalid, status);
        Assert.Equal(Guid.Empty, parsedEventId);
    }
}