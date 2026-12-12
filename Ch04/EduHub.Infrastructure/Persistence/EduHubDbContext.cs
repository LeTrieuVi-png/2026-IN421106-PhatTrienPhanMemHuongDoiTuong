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
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Member>(b =>
    {
        b.ToTable("members");
        b.Property(m => m.StudentId).IsRequired().HasMaxLength(20);
        b.HasIndex(m => m.StudentId).IsUnique();
        b.Property(m => m.FullName).IsRequired().HasMaxLength(150);
        b.Property(m => m.Email).IsRequired().HasMaxLength(200);
        b.HasIndex(m => m.Email).IsUnique();
    });

    modelBuilder.Entity<Club>(b =>
    {
        b.ToTable("clubs");
        b.Property(c => c.Name).IsRequired().HasMaxLength(150);
        b.Property(c => c.Description).HasMaxLength(1000);
    });

    modelBuilder.Entity<Event>(b =>
    {
        b.ToTable("events");
        b.Property(e => e.Name).IsRequired().HasMaxLength(200);
        b.Property(e => e.Capacity).HasDefaultValue(100);
        b.HasOne<Club>().WithMany()
            .HasForeignKey(e => e.ClubId)
            .OnDelete(DeleteBehavior.Cascade);
    });

    modelBuilder.Entity<Registration>(b =>
    {
        b.ToTable("registrations");
        b.Property(r => r.Status).IsRequired().HasMaxLength(20);
        b.HasOne<Member>().WithMany()
            .HasForeignKey(r => r.MemberId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne<Event>().WithMany()
            .HasForeignKey(r => r.EventId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(r => new { r.MemberId, r.EventId }).IsUnique();
    });
}

public async Task SeedAsync(CancellationToken ct = default)
{
    if (await Clubs.AnyAsync(ct)) return;   // đã có dữ liệu thì không seed lại

    var clubs = new[]
    {
        Club.Create("CLB Lập trình", "Học và chia sẻ về lập trình, công nghệ"),
        Club.Create("CLB Tiếng Anh", "Luyện nói và giao tiếp tiếng Anh"),
        Club.Create("CLB Bóng đá", "Giao lưu và thi đấu bóng đá")
    };

    var events = new[]
    {
        Event.Create("Workshop ASP.NET Core", clubs[0].Id, DateTime.UtcNow.AddDays(7), 50),
        Event.Create("English Speaking Night", clubs[1].Id, DateTime.UtcNow.AddDays(14), 2) // sức chứa 2 để demo "đầy"
    };

    var members = new[]
    {
        Member.Create("SV001", "Nguyễn Văn An", "an.nv@example.com"),
        Member.Create("SV002", "Trần Thị Bình", "binh.tt@example.com"),
        Member.Create("SV003", "Lê Minh Châu", "chau.lm@example.com")
    };

    Clubs.AddRange(clubs);
    Events.AddRange(events);
    Members.AddRange(members);
    await SaveChangesAsync(ct);
}
}