using EduHub.Application.Events;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;
using Xunit;

namespace EduHub.Tests.Events;

public class CreateEventCommandTests
{
    [Fact]
    public async Task CreateEvent_WithValidData_ReturnsEvent()
    {
        var club = Club.Create("CLB IT", "Mô tả");
        var clubs = new Mock<IClubRepository>();
        clubs.Setup(c => c.GetByIdAsync(club.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(club);

        var events = new Mock<IEventRepository>();
        var handler = new CreateEventCommandHandler(events.Object, clubs.Object);
        var startTime = DateTime.UtcNow.AddDays(7);
        var command = new CreateEventCommand(club.Id, "Workshop .NET", 50, startTime);

        var ev = await handler.HandleAsync(command);

        Assert.Equal("Workshop .NET", ev.Name);
        Assert.Equal(club.Id, ev.ClubId);
        Assert.Equal(50, ev.Capacity);
        events.Verify(e => e.AddAsync(ev, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public async Task CreateEvent_WithNegativeCapacity_ThrowsException(int invalidCapacity)
    {
        var club = Club.Create("CLB IT", "Mô tả");
        var clubs = new Mock<IClubRepository>();
        clubs.Setup(c => c.GetByIdAsync(club.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(club);

        var events = new Mock<IEventRepository>();
        var handler = new CreateEventCommandHandler(events.Object, clubs.Object);
        var command = new CreateEventCommand(club.Id, "Workshop .NET", invalidCapacity, DateTime.UtcNow.AddDays(7));

        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
        events.Verify(e => e.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateEvent_WhenClubNotFound_ThrowsKeyNotFound()
    {
        var clubs = new Mock<IClubRepository>();
        clubs.Setup(c => c.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Club?)null);

        var events = new Mock<IEventRepository>();
        var handler = new CreateEventCommandHandler(events.Object, clubs.Object);
        var command = new CreateEventCommand(Guid.NewGuid(), "Workshop .NET", 30, DateTime.UtcNow.AddDays(7));

        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.HandleAsync(command));
        events.Verify(e => e.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}