using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure;

public class FileAppLogger : IAppLogger
{
    private readonly string _logFilePath;

    public FileAppLogger(string logFilePath = "club-log.txt")
    {
        _logFilePath = logFilePath;
    }

    public void Log(string message)
    {
        File.AppendAllText(_logFilePath, $"[{DateTime.Now}] {message}\n");
    }
}

public class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _clubs = new();

    public void Add(Club club) => _clubs.Add(club);

    public Club? GetById(Guid id) => _clubs.FirstOrDefault(c => c.Id == id);

    public List<Club> GetAll() => _clubs;
}

public class InMemoryMemberRepository : IMemberRepository
{
    private readonly List<Member> _members = new();

    public void Add(Member member) => _members.Add(member);

    public int CountByClubId(Guid clubId) => _members.Count(m => m.ClubId == clubId);

    public IEnumerable<Member> GetByClubId(Guid clubId) => _members.Where(m => m.ClubId == clubId);
}

/// <summary>Decorator bọc IClubRepository để tự động ghi log mỗi lần truy cập dữ liệu CLB.</summary>
public class LoggingClubRepository : IClubRepository
{
    private readonly IClubRepository _inner;
    private readonly IAppLogger _logger;

    public LoggingClubRepository(IClubRepository inner, IAppLogger logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public void Add(Club club)
    {
        _inner.Add(club);
        _logger.Log($"Club created: {club.Name}");
    }

    public Club? GetById(Guid id)
    {
        _logger.Log($"Querying club by Id: {id}");
        return _inner.GetById(id);
    }

    public List<Club> GetAll()
    {
        _logger.Log("Accessing all clubs");
        return _inner.GetAll();
    }
}