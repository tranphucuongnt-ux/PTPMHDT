using EduHub.Application.Registrations;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;
using Xunit;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IRegistrationRepository> _regs = new();
    private readonly Event _event = Event.Create("Hackathon", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 2);

    public RegisterForEventTests()
    {
        _events.Setup(e => e.GetByIdAsync(_event.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_event);
    }

    private RegisterForEventCommandHandler CreateHandler() => new(_events.Object, _regs.Object);

    [Fact]
    public async Task Register_WhenEventNotFull_CreatesRegistration()
    {
        var memberId = Guid.NewGuid();
        _regs.Setup(r => r.ExistsAsync(_event.Id, memberId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _regs.Setup(r => r.CountByEventAsync(_event.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var reg = await CreateHandler().HandleAsync(new RegisterForEventCommand(_event.Id, memberId));

        Assert.Equal(memberId, reg.MemberId);
        Assert.Equal(_event.Id, reg.EventId);
        _regs.Verify(r => r.AddAsync(reg, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_WhenEventFull_ThrowsException()
    {
        var memberId = Guid.NewGuid();
        _regs.Setup(r => r.ExistsAsync(_event.Id, memberId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _regs.Setup(r => r.CountByEventAsync(_event.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            CreateHandler().HandleAsync(new RegisterForEventCommand(_event.Id, memberId)));
        _regs.Verify(r => r.AddAsync(It.IsAny<Registration>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsException()
    {
        var memberId = Guid.NewGuid();
        _regs.Setup(r => r.ExistsAsync(_event.Id, memberId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            CreateHandler().HandleAsync(new RegisterForEventCommand(_event.Id, memberId)));
        _regs.Verify(r => r.AddAsync(It.IsAny<Registration>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}