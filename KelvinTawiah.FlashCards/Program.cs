using KelvinTawiah.FlashCards.Data;
using KelvinTawiah.FlashCards.Models;
using KelvinTawiah.FlashCards.Services;

// This is a console application for managing flashcards with study sessions.
// 
// StudySession entity tracks:
// - StackId: The flashcard stack being studied
// - StudiedAt: UTC timestamp of the study session
// - Total: Total number of cards studied
// - AgainCount: Cards marked as "again" (need more practice)
// - HardCount: Cards marked as "hard"
// - GoodCount: Cards marked as "good"
// - EasyCount: Cards marked as "easy"
// - Score: Overall score for the session
//
// Usage:
// 1. Configure your database connection string in the DbContext
// 2. Run migrations: dotnet ef migrations add InitialCreate
// 3. Update database: dotnet ef database update
// 4. Use StudySessionService.RecordStudySessionAsync() to record sessions
//
// Study sessions are insert-only - no updates or deletes allowed.
// When a Stack is deleted, all associated StudySessions are cascade deleted.

Console.WriteLine("Flashcards Application - Study Sessions");
Console.WriteLine("Configure database connection and run migrations to get started.");
Console.WriteLine();
Console.WriteLine("Example usage:");
Console.WriteLine("  var studySession = await studySessionService.RecordStudySessionAsync(");
Console.WriteLine("    stackId: 1,");
Console.WriteLine("    total: 20,");
Console.WriteLine("    againCount: 3,");
Console.WriteLine("    hardCount: 5,");
Console.WriteLine("    goodCount: 8,");
Console.WriteLine("    easyCount: 4,");
Console.WriteLine("    score: 78.5m);");