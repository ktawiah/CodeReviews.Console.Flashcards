using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KelvinTawiah.FlashCards.Data;

/// <summary>
/// Design-time factory for EF Core migrations.
/// This allows migrations to be created without a running application.
/// </summary>
public class FlashcardsDbContextFactory : IDesignTimeDbContextFactory<FlashcardsDbContext>
{
    public FlashcardsDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FlashcardsDbContext>();
        
        // Use a default connection string for migrations
        // In production, this should come from configuration
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=FlashcardsDb;Trusted_Connection=True;");

        return new FlashcardsDbContext(optionsBuilder.Options);
    }
}
