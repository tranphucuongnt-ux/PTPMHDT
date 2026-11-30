using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

public interface IAppLogger
{
    void Log(string message);
}

public interface IClubRepository
{
    void Add(Club club);
    Club? GetById(Guid id);
    List<Club> GetAll();
}

public interface IMemberRepository
{
    void Add(Member member);
    int CountByClubId(Guid clubId);
    IEnumerable<Member> GetByClubId(Guid clubId);
}

public enum NotificationChannel
{
    Gmail,
    Yahoo,
    Sms,
    Generic
}

public interface INotificationService
{
    void Send(string recipient, string message);
}

public interface INotificationServiceFactory
{
    INotificationService Create(NotificationChannel channel);
    INotificationService CreateFromEmail(string email);
}

public interface IReportStrategy
{
    void Generate(IEnumerable<Club> clubs, IMemberRepository memberRepository);
}

public interface IEventObserver
{
    void OnEventCreated(Event ev, Club club);
}