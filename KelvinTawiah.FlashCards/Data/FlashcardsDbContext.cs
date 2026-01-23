using Microsoft.EntityFrameworkCore;
using KelvinTawiah.FlashCards.Entities;

namespace KelvinTawiah.FlashCards.Data;

public class FlashcardsDbContext : DbContext
{
    public DbSet<Stack> Stacks { get; set; }
    public DbSet<Flashcard> Flashcards { get; set; }
    public DbSet<StudySession> StudySessions { get; set; }

    public FlashcardsDbContext(DbContextOptions<FlashcardsDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Stack
        modelBuilder.Entity<Stack>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            // Configure cascade delete for Flashcards
            entity.HasMany(e => e.Flashcards)
                .WithOne(f => f.Stack)
                .HasForeignKey(f => f.StackId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure cascade delete for StudySessions
            entity.HasMany(e => e.StudySessions)
                .WithOne(s => s.Stack)
                .HasForeignKey(s => s.StackId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Flashcard
        modelBuilder.Entity<Flashcard>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Front).IsRequired();
            entity.Property(e => e.Back).IsRequired();
            entity.Property(e => e.Tag).HasMaxLength(100);
            entity.Property(e => e.Familiarity).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();
            entity.Property(e => e.ReviewCount).IsRequired();
        });

        // Configure StudySession
        modelBuilder.Entity<StudySession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.StudiedAt).IsRequired();
            entity.Property(e => e.Total).IsRequired();
            entity.Property(e => e.AgainCount).IsRequired();
            entity.Property(e => e.HardCount).IsRequired();
            entity.Property(e => e.GoodCount).IsRequired();
            entity.Property(e => e.EasyCount).IsRequired();
            entity.Property(e => e.Score).IsRequired();
        });
    }
}
