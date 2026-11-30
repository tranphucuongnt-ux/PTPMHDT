namespace EduHub.Ch02.Domain;

/// <summary>Câu lạc bộ. Quy tắc nghiệp vụ nên nằm ở đây, không nằm trong ClubManager.</summary>
public class Club
{
    public const int MaxMembers = 50;
    public const int MaxNameLength = 100;

    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }

    // Luật kiểm tra tên câu lạc bộ
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên câu lạc bộ không được để trống.", nameof(name));

        if (name.Trim().Length > MaxNameLength)
            throw new ArgumentException($"Tên câu lạc bộ không được vượt quá {MaxNameLength} ký tự.", nameof(name));

        return new Club
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description ?? string.Empty
        };
    }

    // Trả về true khi số thành viên hiện tại còn nhỏ hơn MaxMembers
    public bool HasRoom(int currentMemberCount)
    {
        return currentMemberCount < MaxMembers;
    }
}