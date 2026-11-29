using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Infrastructure;
using EduHub.Ch02.Patterns;
using EduHub.Ch02.Services;

namespace EduHub.Ch02;

/// <summary>
/// Facade điều phối các Service đã tách theo chuẩn SOLID và Design Patterns.
/// </summary>
public class ClubManager
{
    private readonly ClubService _clubService;
    private readonly EventService _eventService;
    private readonly ReportService _reportService;

    public ClubManager(ClubService clubService, EventService eventService, ReportService reportService)
    {
        _clubService = clubService;
        _eventService = eventService;
        _reportService = reportService;
    }

    public ClubManager()
    {
        IAppLogger logger = new FileAppLogger();
        IClubRepository clubRepo = new LoggingClubRepository(new InMemoryClubRepository(), logger);
        IMemberRepository memberRepo = new InMemoryMemberRepository();
        INotificationServiceFactory notificationFactory = new NotificationServiceFactory();

        var observers = new List<IEventObserver>
        {
            new EmailNotifier(memberRepo, notificationFactory.Create(NotificationChannel.Generic)),
            new LogNotifier(logger)
        };

        _clubService = new ClubService(clubRepo, memberRepo, notificationFactory, logger);
        _eventService = new EventService(clubRepo, observers);
        _reportService = new ReportService(clubRepo, memberRepo, logger);
    }

    public void CreateClub(string name, string description, string presidentEmail) =>
        _clubService.CreateClub(name, description, presidentEmail);

    public void AddMemberToClub(Guid clubId, string memberName, string email) =>
        _clubService.AddMemberToClub(clubId, memberName, email);

    public Event CreateEvent(Guid clubId, string title, DateTime date) =>
        _eventService.CreateEvent(clubId, title, date);

    public void PrintClubReport() =>
        _reportService.Generate(new ConsoleReportStrategy());

    public void PrintClubCsvReport() =>
        _reportService.Generate(new CsvReportStrategy());

    public List<Club> GetAllClubs() =>
        _clubService.GetAllClubs();
}