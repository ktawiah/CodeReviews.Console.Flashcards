using Microsoft.EntityFrameworkCore;
using KelvinTawiah.FlashCards.Models;

namespace KelvinTawiah.FlashCards.Data;

public class FlashcardsDbContext : DbContext
{
    public FlashcardsDbContext(DbContextOptions<FlashcardsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Stack> Stacks { get; set; }
    public DbSet<StudySession> StudySessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure cascade delete from Stacks to StudySessions
        modelBuilder.Entity<StudySession>()
            .HasOne(ss => ss.Stack)
            .WithMany(s => s.StudySessions)
            .HasForeignKey(ss => ss.StackId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure StudiedAt to use UTC
        modelBuilder.Entity<StudySession>()
            .Property(ss => ss.StudiedAt)
            .HasConversion(
                v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        // Configure CreatedAt to use UTC
        modelBuilder.Entity<Stack>()
            .Property(s => s.CreatedAt)
            .HasConversion(
                v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
    }
}
