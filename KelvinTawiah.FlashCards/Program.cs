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
optionsBuilder.UseSqlServer(configuration.GetConnectionString("FlashcardsDb"));

using var context = new FlashcardsDbContext(optionsBuilder.Options);

// Ensure database is created
try
{
    await context.Database.MigrateAsync();
    Console.WriteLine("Database ready.\n");
}
catch (Exception ex)
{
    Console.WriteLine($"Database error: {ex.Message}");
    Console.WriteLine("Please ensure SQL Server LocalDB is running.");
    Console.WriteLine("Press any key to exit...");
    Console.ReadKey();
    return;
}

// Run the application
var mainMenu = new MainMenu(context);
await mainMenu.ShowAsync();

Console.WriteLine("\nGoodbye!");