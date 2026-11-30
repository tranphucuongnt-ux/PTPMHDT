using System.ComponentModel.DataAnnotations;
using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;
using Xunit;

namespace EduHub.Tests.Clubs;

public class CreateClubCommandTests
{
    [Fact]
    public async Task CreateClub_WithValidName_SavesAndReturnsClub()
    {
        var repo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(repo.Object);
        var command = new CreateClubCommand("  CLB Lập trình  ", "CLB công nghệ thông tin");

        var club = await handler.HandleAsync(command);

        Assert.Equal("CLB Lập trình", club.Name);
        repo.Verify(r => r.AddAsync(club, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateClub_WhenNameEmpty_ThrowsValidationException(string emptyName)
    {
        var repo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(repo.Object);
        var command = new CreateClubCommand(emptyName, "Mô tả");

        await Assert.ThrowsAsync<ValidationException>(() => handler.HandleAsync(command));
        repo.Verify(r => r.AddAsync(It.IsAny<Club>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}