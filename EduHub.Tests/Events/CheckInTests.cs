using EduHub.Domain.Entities;
using Xunit;

namespace EduHub.Tests.Events;

public class CheckInTests
{
    [Fact]
    public void Verify_FirstTime_SetsIsVerifiedTrue()
    {
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var utcNow = DateTime.UtcNow;

        checkIn.Verify(utcNow);

        Assert.True(checkIn.IsVerified);
        Assert.Equal(utcNow, checkIn.CheckedInAt);
    }

    [Fact]
    public void Verify_SecondTime_ThrowsInvalidOperation()
    {
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var utcNow = DateTime.UtcNow;
        checkIn.Verify(utcNow);

        Assert.Throws<InvalidOperationException>(() => checkIn.Verify(utcNow.AddMinutes(1)));
    }
}