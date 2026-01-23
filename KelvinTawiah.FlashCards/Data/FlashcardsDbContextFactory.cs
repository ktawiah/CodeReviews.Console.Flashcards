using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace KelvinTawiah.FlashCards.Data;

public class FlashcardsDbContextFactory : IDesignTimeDbContextFactory<FlashcardsDbContext>
{
    public FlashcardsDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<FlashcardsDbContext>();
        optionsBuilder.UseSqlServer(configuration.GetConnectionString("FlashcardsDb"));

        return new FlashcardsDbContext(optionsBuilder.Options);
    }
}
