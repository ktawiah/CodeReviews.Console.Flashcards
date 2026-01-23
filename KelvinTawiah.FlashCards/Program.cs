using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using KelvinTawiah.FlashCards.Data;
using KelvinTawiah.FlashCards.UI;

// Load configuration
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Setup DbContext
var optionsBuilder = new DbContextOptionsBuilder<FlashcardsDbContext>();
var useInMemory = configuration.GetValue<bool>("UseInMemoryDatabase");

if (useInMemory)
{
    optionsBuilder.UseInMemoryDatabase("FlashcardsDb");
    Console.WriteLine("Using in-memory database.\n");
}
else
{
    optionsBuilder.UseSqlServer(configuration.GetConnectionString("FlashcardsDb"));
}

using var context = new FlashcardsDbContext(optionsBuilder.Options);

// Ensure database is created
try
{
    if (!useInMemory)
    {
        await context.Database.MigrateAsync();
        Console.WriteLine("Database ready.\n");
    }
    else
    {
        await context.Database.EnsureCreatedAsync();
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Database error: {ex.Message}");
    if (!useInMemory)
    {
        Console.WriteLine("Please ensure SQL Server LocalDB is running.");
        Console.WriteLine("Or set UseInMemoryDatabase to true in appsettings.json for testing.");
    }
    Console.WriteLine("Press any key to exit...");
    Console.ReadKey();
    return;
}

// Run the application
var mainMenu = new MainMenu(context);
await mainMenu.ShowAsync();

Console.WriteLine("\nGoodbye!");