using EduHub.Ch02;
using EduHub.Ch02.Domain;

namespace Ch02.Refactor.Tests;

// Mẫu AAA: Arrange (chuẩn bị) - Act (thực hiện) - Assert (kiểm tra).
// Mỗi test chỉ kiểm tra MỘT hành vi. Đặt tên: TênMethod_TìnhHuống_KếtQuảMongĐợi.
public class DomainTests
{
    // Test mẫu đã viết sẵn: chạy được ngay trên ClubManager hiện tại.
    [Fact]
    public void CreateClub_WithEmptyName_ThrowsArgumentException()
    {
        // Arrange
        var manager = new ClubManager();

        // Act
        var act = () => manager.CreateClub("", "mô tả", "p@gmail.com");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Club_Create_WithValidName_ReturnsClub()
    {
        // Arrange
        var name = "CLB Lập Trình";
        var description = "Nơi chia sẻ kiến thức phần mềm";

        // Act
        var club = Club.Create(name, description);

        // Assert
        Assert.NotNull(club);
        Assert.NotEqual(Guid.Empty, club.Id);
        Assert.Equal(name, club.Name);
        Assert.Equal(description, club.Description);
    }

    [Fact]
    public void Club_Create_WithInvalidName_ThrowsArgumentException()
    {
        // Arrange
        var emptyName = "   ";
        var tooLongName = new string('A', Club.MaxNameLength + 1);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Club.Create(emptyName, "mô tả"));
        Assert.Throws<ArgumentException>(() => Club.Create(tooLongName, "mô tả"));
    }

    [Fact]
    public void Club_HasRoom_AtMaxMembers_ReturnsFalse()
    {
        // Arrange
        var club = Club.Create("CLB Tiếng Anh", "Giao tiếp hàng tuần");

        // Act
        var hasRoomAt49 = club.HasRoom(Club.MaxMembers - 1);
        var hasRoomAt50 = club.HasRoom(Club.MaxMembers);

        // Assert
        Assert.True(hasRoomAt49);
        Assert.False(hasRoomAt50);
    }

    [Fact]
    public void Event_Register_NewMember_ReturnsTrue()
    {
        // Arrange
        var ev = new Event
        {
            Id = Guid.NewGuid(),
            ClubId = Guid.NewGuid(),
            Title = "Workshop SOLID",
            Date = DateTime.UtcNow.AddDays(3)
        };
        var memberId = Guid.NewGuid();

        // Act
        var result = ev.Register(memberId);

        // Assert
        Assert.True(result);
        Assert.Contains(memberId, ev.RegisteredMemberIds);
    }

    [Fact]
    public void Event_Register_SameMemberTwice_ReturnsFalse()
    {
        // Arrange
        var ev = new Event
        {
            Id = Guid.NewGuid(),
            ClubId = Guid.NewGuid(),
            Title = "Hackathon 2026",
            Date = DateTime.UtcNow.AddDays(7)
        };
        var memberId = Guid.NewGuid();
        ev.Register(memberId);

        // Act
        var secondRegisterResult = ev.Register(memberId);

        // Assert
        Assert.False(secondRegisterResult);
        Assert.Single(ev.RegisteredMemberIds);
    }

    [Fact]
    public void Event_CheckIn_UnregisteredMember_ThrowsInvalidOperationException()
    {
        // Arrange
        var ev = new Event
        {
            Id = Guid.NewGuid(),
            ClubId = Guid.NewGuid(),
            Title = "Tech Talk C#",
            Date = DateTime.UtcNow.AddDays(1)
        };
        var unregisteredMemberId = Guid.NewGuid();

        // Act
        var act = () => ev.CheckIn(unregisteredMemberId);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}