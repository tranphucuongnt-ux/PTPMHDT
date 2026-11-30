using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _eventsMock = new();
    private readonly Mock<IRegistrationRepository> _registrationsMock = new();
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly RegisterForEventCommandHandler _handler;

    public RegisterForEventTests()
    {
        _handler = new RegisterForEventCommandHandler(
            _eventsMock.Object,
            _registrationsMock.Object,
            _uowMock.Object,
            NullLogger<RegisterForEventCommandHandler>.Instance);
    }

    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        var ev = Event.Create("Workshop .NET", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 10);
        var memberId = Guid.NewGuid();
        var command = new RegisterForEventCommand(memberId, ev.Id);

        _eventsMock.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ev);
        _registrationsMock.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _registrationsMock.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _registrationsMock.Setup(r => r.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        var result = await _handler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal(memberId, result.MemberId);
        Assert.Equal(ev.Id, result.EventId);
        _registrationsMock.Verify(r => r.Add(It.IsAny<Registration>()), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        var command = new RegisterForEventCommand(Guid.NewGuid(), Guid.NewGuid());
        _eventsMock.Setup(e => e.GetByIdAsync(command.EventId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Event?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));

        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        var ev = Event.Create("Workshop .NET", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 10);
        var memberId = Guid.NewGuid();
        var command = new RegisterForEventCommand(memberId, ev.Id);

        _eventsMock.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ev);
        _registrationsMock.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _registrationsMock.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() => _handler.HandleAsync(command));

        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRule()
    {
        var ev = Event.Create("Workshop .NET", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 2);
        var memberId = Guid.NewGuid();
        var command = new RegisterForEventCommand(memberId, ev.Id);

        _eventsMock.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ev);
        _registrationsMock.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _registrationsMock.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _registrationsMock.Setup(r => r.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _handler.HandleAsync(command));

        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}