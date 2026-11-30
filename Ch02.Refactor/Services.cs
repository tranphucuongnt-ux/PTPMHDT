using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

public class ClubService
{
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly INotificationServiceFactory _notificationFactory;
    private readonly IAppLogger _logger;

    public ClubService(
        IClubRepository clubRepository,
        IMemberRepository memberRepository,
        INotificationServiceFactory notificationFactory,
        IAppLogger logger)
    {
        _clubRepository = clubRepository;
        _memberRepository = memberRepository;
        _notificationFactory = notificationFactory;
        _logger = logger;
    }

    public Club CreateClub(string name, string description, string presidentEmail)
    {
        var club = Club.Create(name, description);
        _clubRepository.Add(club);

        var notifier = _notificationFactory.CreateFromEmail(presidentEmail);
        notifier.Send(presidentEmail, $"Club '{club.Name}' has been created.");
        return club;
    }

    public void AddMemberToClub(Guid clubId, string memberName, string email)
    {
        var club = _clubRepository.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        var currentCount = _memberRepository.CountByClubId(clubId);
        if (!club.HasRoom(currentCount))
            throw new InvalidOperationException($"Club is full (max {Club.MaxMembers} members)");

        var member = new Member
        {
            Id = Guid.NewGuid(),
            Name = memberName,
            Email = email,
            ClubId = clubId
        };
        _memberRepository.Add(member);
        _logger.Log($"Member {memberName} joined {club.Name}");

        var notifier = _notificationFactory.CreateFromEmail(email);
        notifier.Send(email, $"Welcome to {club.Name}");
    }

    public List<Club> GetAllClubs() => _clubRepository.GetAll();
}

public class EventService
{
    private readonly IClubRepository _clubRepository;
    private readonly List<IEventObserver> _observers;

    public EventService(IClubRepository clubRepository, IEnumerable<IEventObserver> observers)
    {
        _clubRepository = clubRepository;
        _observers = observers.ToList();
    }

    public void Subscribe(IEventObserver observer) => _observers.Add(observer);

    public Event CreateEvent(Guid clubId, string title, DateTime date)
    {
        var club = _clubRepository.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        var ev = new Event
        {
            Id = Guid.NewGuid(),
            ClubId = clubId,
            Title = title,
            Date = date
        };

        foreach (var observer in _observers)
        {
            observer.OnEventCreated(ev, club);
        }

        return ev;
    }
}

public class ReportService
{
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IAppLogger _logger;

    public ReportService(IClubRepository clubRepository, IMemberRepository memberRepository, IAppLogger logger)
    {
        _clubRepository = clubRepository;
        _memberRepository = memberRepository;
        _logger = logger;
    }

    public void Generate(IReportStrategy strategy)
    {
        var clubs = _clubRepository.GetAll();
        strategy.Generate(clubs, _memberRepository);
        _logger.Log($"Report generated using {strategy.GetType().Name}");
    }
}