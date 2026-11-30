using EduHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.HasKey(m => m.Id);

            b.Property(m => m.StudentId)
                .HasMaxLength(20)
                .IsRequired();
            b.HasIndex(m => m.StudentId)
                .IsUnique();

            b.Property(m => m.FullName)
                .HasMaxLength(150)
                .IsRequired();

            b.Property(m => m.Email)
                .HasMaxLength(200)
                .IsRequired();
            b.HasIndex(m => m.Email)
                .IsUnique();
        });

        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.HasKey(c => c.Id);

            b.Property(c => c.Name)
                .HasMaxLength(150)
                .IsRequired();

            b.Property(c => c.Description)
                .HasMaxLength(1000);
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.HasKey(e => e.Id);

            b.Property(e => e.Name)
                .HasMaxLength(200)
                .IsRequired();

            b.Property(e => e.Capacity)
                .HasDefaultValue(100);

            b.HasOne<Club>()
                .WithMany()
                .HasForeignKey(e => e.ClubId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Registration>(b =>
        {
            b.ToTable("registrations");
            b.HasKey(r => r.Id);

            b.Property(r => r.Status)
                .HasMaxLength(20)
                .IsRequired();

            b.HasOne<Member>()
                .WithMany()
                .HasForeignKey(r => r.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne<Event>()
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(r => new { r.MemberId, r.EventId })
                .IsUnique();
        });
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct))
        {
            return;
        }

        var club1 = Club.Create("CLB Lập trình & AI", "Nơi chia sẻ kiến thức lập trình, thuật toán và trí tuệ nhân tạo");
        var club2 = Club.Create("CLB Tiếng Anh", "Môi trường giao tiếp tiếng Anh và tổ chức các buổi workshop học thuật");
        var club3 = Club.Create("CLB Tình nguyện Xanh", "Các hoạt động tình nguyện vì cộng đồng và bảo vệ môi trường");
        await Clubs.AddRangeAsync([club1, club2, club3], ct);

        var event1 = Event.Create(
            "Workshop Thực hành .NET & PostgreSQL",
            club1.Id,
            DateTime.UtcNow.AddDays(7),
            2,
            "Hướng dẫn xây dựng Web API với EF Core và PostgreSQL",
            "Phòng Lab B201");

        var event2 = Event.Create(
            "English Speaking Club: Tech & Career",
            club2.Id,
            DateTime.UtcNow.AddDays(14),
            100,
            "Thảo luận tiếng Anh chủ đề định hướng nghề nghiệp ngành CNTT",
            "Hội trường A");
        await Events.AddRangeAsync([event1, event2], ct);

        var member1 = Member.Create("0024416889", "Nguyễn Văn An", "an.nv@student.edu.vn");
        var member2 = Member.Create("0024416890", "Trần Thị Bình", "binh.tt@student.edu.vn");
        var member3 = Member.Create("0024416891", "Lê Hoàng Cường", "cuong.lh@student.edu.vn");
        await Members.AddRangeAsync([member1, member2, member3], ct);

        await SaveChangesAsync(ct);
    }
}