using KelvinTawiah.FlashCards.Data;
using KelvinTawiah.FlashCards.Entities;

namespace KelvinTawiah.FlashCards.UI;

public class StudySessionManager
{
    private readonly FlashcardsDbContext _context;

    public StudySessionManager(FlashcardsDbContext context)
    {
        _context = context;
    }

    public async Task StudyFlashcardsAsync(List<Flashcard> flashcards, int? stackId)
    {
        if (!flashcards.Any())
        {
            return;
        }

        int againCount = 0, hardCount = 0, goodCount = 0, easyCount = 0;
        var reviewedCards = new List<(Flashcard card, int response)>();

        Console.Clear();
        Console.WriteLine($"=== STUDY SESSION ===");
        Console.WriteLine($"Total flashcards: {flashcards.Count}\n");
        Console.WriteLine("Press any key to start...");
        Console.ReadKey();

        for (int i = 0; i < flashcards.Count; i++)
        {
            var flashcard = flashcards[i];

            Console.Clear();
            Console.WriteLine($"=== Card {i + 1} of {flashcards.Count} ===\n");
            Console.WriteLine($"Front: {flashcard.Front}\n");
            Console.WriteLine("Press any key to reveal the back...");
            Console.ReadKey();

            Console.WriteLine($"\nBack: {flashcard.Back}\n");
            Console.WriteLine("How well did you know this?");
            Console.WriteLine("1 - Again (didn't know)");
            Console.WriteLine("2 - Hard (struggled)");
            Console.WriteLine("3 - Good (knew it)");
            Console.WriteLine("4 - Easy (very easy)");
            Console.Write("\nYour response: ");

            int response = 0;
            while (response < 1 || response > 4)
            {
                if (int.TryParse(Console.ReadLine(), out response) && response >= 1 && response <= 4)
                {
                    break;
                }
                Console.Write("Invalid. Enter 1-4: ");
            }

            reviewedCards.Add((flashcard, response));

            switch (response)
            {
                case 1:
                    againCount++;
                    flashcard.Familiarity = Math.Max(0, flashcard.Familiarity - 1);
                    break;
                case 2:
                    hardCount++;
                    break;
                case 3:
                    goodCount++;
                    flashcard.Familiarity++;
                    break;
                case 4:
                    easyCount++;
                    flashcard.Familiarity += 2;
                    break;
            }

            flashcard.ReviewedAt = DateTime.UtcNow;
            flashcard.ReviewCount++;
            flashcard.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        // Calculate score (0-100)
        int total = flashcards.Count;
        double score = 0;
        if (total > 0)
        {
            // Weight: Easy=100%, Good=75%, Hard=40%, Again=0%
            score = ((easyCount * 100.0) + (goodCount * 75.0) + (hardCount * 40.0)) / total;
        }

        // Record study session for each unique stack
        if (stackId.HasValue)
        {
            // Single stack study
            var studySession = new StudySession
            {
                StackId = stackId.Value,
                StudiedAt = DateTime.UtcNow,
                Total = total,
                AgainCount = againCount,
                HardCount = hardCount,
                GoodCount = goodCount,
                EasyCount = easyCount,
                Score = Math.Round(score, 2)
            };
            _context.StudySessions.Add(studySession);
        }
        else
        {
            // Study all stacks - create a session for each stack
            var stackGroups = reviewedCards.GroupBy(rc => rc.card.StackId);
            foreach (var group in stackGroups)
            {
                int stackAgainCount = 0, stackHardCount = 0, stackGoodCount = 0, stackEasyCount = 0;
                foreach (var (card, resp) in group)
                {
                    switch (resp)
                    {
                        case 1: stackAgainCount++; break;
                        case 2: stackHardCount++; break;
                        case 3: stackGoodCount++; break;
                        case 4: stackEasyCount++; break;
                    }
                }

                int stackTotal = group.Count();
                double stackScore = 0;
                if (stackTotal > 0)
                {
                    stackScore = ((stackEasyCount * 100.0) + (stackGoodCount * 75.0) + (stackHardCount * 40.0)) / stackTotal;
                }

                var studySession = new StudySession
                {
                    StackId = group.Key,
                    StudiedAt = DateTime.UtcNow,
                    Total = stackTotal,
                    AgainCount = stackAgainCount,
                    HardCount = stackHardCount,
                    GoodCount = stackGoodCount,
                    EasyCount = stackEasyCount,
                    Score = Math.Round(stackScore, 2)
                };
                _context.StudySessions.Add(studySession);
            }
        }

        await _context.SaveChangesAsync();

        // Show summary
        Console.Clear();
        Console.WriteLine("=== STUDY SESSION COMPLETE ===\n");
        Console.WriteLine($"Total cards reviewed: {total}");
        Console.WriteLine($"Again: {againCount}");
        Console.WriteLine($"Hard: {hardCount}");
        Console.WriteLine($"Good: {goodCount}");
        Console.WriteLine($"Easy: {easyCount}");
        Console.WriteLine($"Score: {score:F2}%\n");
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}
