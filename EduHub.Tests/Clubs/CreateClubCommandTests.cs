using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Clubs;

public class CreateClubCommandTests
{
    [Fact]
    public async Task CreateClub_WithValidName_ReturnsCreatedClub()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("Tech Club", "Câu lạc bộ công nghệ");

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Tech Club", result.Name);
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateClub_WithEmptyName_ThrowsException()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("", "Description");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }

    [Fact]
    public async Task CreateClub_WithWhitespaceName_ThrowsException()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("   ", "Description");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }

    [Fact]
    public async Task CreateClub_WithNameLongerThan50Chars_ThrowsException()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand(new string('A', 51), "Description");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }
}

public class GetClubsQueryTests
{
    [Fact]
    public async Task GetClubs_WhenEmpty_ReturnsEmptyList()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetAllAsync(default))
                .ReturnsAsync(Enumerable.Empty<Club>());
        var handler = new GetClubsQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubsQuery());

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetClubs_WhenClubsExist_ReturnsAllClubs()
    {
        // Arrange
        var clubs = new List<Club>
        {
            Club.Create("Tech Club", "CLB Công nghệ"),
            Club.Create("English Club", "CLB Tiếng Anh")
        };
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetAllAsync(default)).ReturnsAsync(clubs);
        var handler = new GetClubsQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubsQuery());

        // Assert
        Assert.Equal(2, result.Count());
    }
}

public class GetClubByIdQueryTests
{
    [Fact]
    public async Task GetClubById_WhenExists_ReturnsClub()
    {
        // Arrange
        var club = Club.Create("Tech Club", "CLB Công nghệ");
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(club.Id, default)).ReturnsAsync(club);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubByIdQuery(club.Id));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(club.Id, result.Id);
        Assert.Equal("Tech Club", result.Name);
    }

    [Fact]
    public async Task GetClubById_WhenNotFound_ReturnsNull()
    {
        // Arrange
        var id = Guid.NewGuid();
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Club?)null);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubByIdQuery(id));

        // Assert
        Assert.Null(result);
    }
}

public class DeleteClubCommandTests
{
    [Fact]
    public async Task DeleteClub_WhenExists_CallsDeleteAsyncOnce()
    {
        // Arrange
        var id = Guid.NewGuid();
        var mockRepo = new Mock<IClubRepository>();
        var handler = new DeleteClubCommandHandler(mockRepo.Object);

        // Act
        await handler.HandleAsync(new DeleteClubCommand(id));

        // Assert
        mockRepo.Verify(r => r.DeleteAsync(id, default), Times.Once);
    }

    [Fact]
    public async Task DeleteClub_WhenNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.DeleteAsync(id, default))
                .ThrowsAsync(new KeyNotFoundException());
        var handler = new DeleteClubCommandHandler(mockRepo.Object);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.HandleAsync(new DeleteClubCommand(id)));
    }
}