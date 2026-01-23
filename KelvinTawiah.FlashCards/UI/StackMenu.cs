using Microsoft.EntityFrameworkCore;
using KelvinTawiah.FlashCards.Data;
using KelvinTawiah.FlashCards.Entities;
using KelvinTawiah.FlashCards.Services;
using KelvinTawiah.FlashCards.DTOs;

namespace KelvinTawiah.FlashCards.UI;

public class StackMenu
{
    private readonly FlashcardsDbContext _context;
    private readonly int _stackId;

    public StackMenu(FlashcardsDbContext context, int stackId)
    {
        _context = context;
        _stackId = stackId;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            var stack = await _context.Stacks
                .Include(s => s.Flashcards)
                .FirstOrDefaultAsync(s => s.Id == _stackId);

            if (stack == null)
            {
                Console.WriteLine("Stack not found. Press any key to return...");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine($"=== STACK: {stack.Name} ===\n");

            var stackDto = MappingService.ToDto(stack);

            if (stackDto.Flashcards.Any())
            {
                Console.WriteLine("Flashcards:");
                foreach (var card in stackDto.Flashcards)
                {
                    Console.WriteLine($"{card.DisplayId}. {card.Front}");
                    if (!string.IsNullOrEmpty(card.Tag))
                    {
                        Console.WriteLine($"   Tag: {card.Tag}");
                    }
                    Console.WriteLine($"   Familiarity: {card.Familiarity} | Reviews: {card.ReviewCount}");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("No flashcards in this stack yet.\n");
            }

            Console.WriteLine("V - View flashcard details");
            Console.WriteLine("A - Add flashcard");
            Console.WriteLine("E - Edit flashcard");
            Console.WriteLine("D - Delete flashcard");
            if (stackDto.Flashcards.Any())
            {
                Console.WriteLine("S - Study this stack");
            }
            Console.WriteLine("B - Back to main menu");
            Console.Write("\nChoice: ");

            var choice = Console.ReadLine()?.Trim().ToUpper();

            if (choice == "B")
            {
                return;
            }
            else if (choice == "V")
            {
                await ViewFlashcardAsync(stackDto);
            }
            else if (choice == "A")
            {
                await AddFlashcardAsync(stack);
            }
            else if (choice == "E")
            {
                await EditFlashcardAsync(stack, stackDto);
            }
            else if (choice == "D")
            {
                await DeleteFlashcardAsync(stack, stackDto);
            }
            else if (choice == "S" && stackDto.Flashcards.Any())
            {
                await StudyStackAsync(stack);
            }
            else
            {
                Console.WriteLine("\nInvalid choice. Press any key to continue...");
                Console.ReadKey();
            }
        }
    }

    private async Task ViewFlashcardAsync(StackDto stackDto)
    {
        if (!stackDto.Flashcards.Any())
        {
            Console.WriteLine("\nNo flashcards to view. Press any key to continue...");
            Console.ReadKey();
            return;
        }

        Console.Write("\nEnter flashcard number to view: ");
        if (int.TryParse(Console.ReadLine(), out int displayId) && displayId >= 1 && displayId <= stackDto.Flashcards.Count)
        {
            var card = stackDto.Flashcards[displayId - 1];
            Console.Clear();
            Console.WriteLine($"=== FLASHCARD #{card.DisplayId} ===\n");
            Console.WriteLine($"Front: {card.Front}");
            Console.WriteLine($"Back: {card.Back}");
            if (!string.IsNullOrEmpty(card.Tag))
            {
                Console.WriteLine($"Tag: {card.Tag}");
            }
            Console.WriteLine($"Familiarity: {card.Familiarity}");
            Console.WriteLine($"Review Count: {card.ReviewCount}");
            if (card.ReviewedAt.HasValue)
            {
                Console.WriteLine($"Last Reviewed: {card.ReviewedAt.Value:g}");
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Invalid flashcard number. Press any key to continue...");
            Console.ReadKey();
        }
    }

    private async Task AddFlashcardAsync(Stack stack)
    {
        Console.Write("\nFront: ");
        var front = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(front))
        {
            Console.WriteLine("Front cannot be empty. Press any key to continue...");
            Console.ReadKey();
            return;
        }

        Console.Write("Back: ");
        var back = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(back))
        {
            Console.WriteLine("Back cannot be empty. Press any key to continue...");
            Console.ReadKey();
            return;
        }

        Console.Write("Tag (optional): ");
        var tag = Console.ReadLine()?.Trim();

        var now = DateTime.UtcNow;
        var flashcard = new Flashcard
        {
            StackId = stack.Id,
            Front = front,
            Back = back,
            Tag = string.IsNullOrWhiteSpace(tag) ? null : tag,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Flashcards.Add(flashcard);
        stack.UpdatedAt = now;
        await _context.SaveChangesAsync();

        Console.WriteLine("\nFlashcard added successfully! Press any key to continue...");
        Console.ReadKey();
    }

    private async Task EditFlashcardAsync(Stack stack, StackDto stackDto)
    {
        if (!stackDto.Flashcards.Any())
        {
            Console.WriteLine("\nNo flashcards to edit. Press any key to continue...");
            Console.ReadKey();
            return;
        }

        Console.Write("\nEnter flashcard number to edit: ");
        if (int.TryParse(Console.ReadLine(), out int displayId) && displayId >= 1 && displayId <= stackDto.Flashcards.Count)
        {
            var flashcardEntity = stack.Flashcards.OrderBy(f => f.Id).Skip(displayId - 1).First();

            Console.Write($"Front [{flashcardEntity.Front}]: ");
            var front = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(front))
            {
                flashcardEntity.Front = front;
            }

            Console.Write($"Back [{flashcardEntity.Back}]: ");
            var back = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(back))
            {
                flashcardEntity.Back = back;
            }

            Console.Write($"Tag [{flashcardEntity.Tag ?? "(none)"}]: ");
            var tag = Console.ReadLine()?.Trim();
            if (tag != null)
            {
                flashcardEntity.Tag = string.IsNullOrWhiteSpace(tag) ? null : tag;
            }

            flashcardEntity.UpdatedAt = DateTime.UtcNow;
            stack.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            Console.WriteLine("\nFlashcard updated successfully! Press any key to continue...");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Invalid flashcard number. Press any key to continue...");
            Console.ReadKey();
        }
    }

    private async Task DeleteFlashcardAsync(Stack stack, StackDto stackDto)
    {
        if (!stackDto.Flashcards.Any())
        {
            Console.WriteLine("\nNo flashcards to delete. Press any key to continue...");
            Console.ReadKey();
            return;
        }

        Console.Write("\nEnter flashcard number to delete: ");
        if (int.TryParse(Console.ReadLine(), out int displayId) && displayId >= 1 && displayId <= stackDto.Flashcards.Count)
        {
            var flashcardEntity = stack.Flashcards.OrderBy(f => f.Id).Skip(displayId - 1).First();

            Console.Write($"Are you sure you want to delete this flashcard? (Y/N): ");
            var confirm = Console.ReadLine()?.Trim().ToUpper();

            if (confirm == "Y")
            {
                _context.Flashcards.Remove(flashcardEntity);
                stack.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                Console.WriteLine("\nFlashcard deleted successfully! Press any key to continue...");
            }
            else
            {
                Console.WriteLine("\nDeletion cancelled. Press any key to continue...");
            }
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Invalid flashcard number. Press any key to continue...");
            Console.ReadKey();
        }
    }

    private async Task StudyStackAsync(Stack stack)
    {
        var flashcards = await _context.Flashcards
            .Where(f => f.StackId == _stackId)
            .OrderBy(f => f.Id)
            .ToListAsync();

        if (!flashcards.Any())
        {
            Console.WriteLine("\nNo flashcards to study. Press any key to continue...");
            Console.ReadKey();
            return;
        }

        var studySession = new StudySessionManager(_context);
        await studySession.StudyFlashcardsAsync(flashcards, _stackId);
    }
}
