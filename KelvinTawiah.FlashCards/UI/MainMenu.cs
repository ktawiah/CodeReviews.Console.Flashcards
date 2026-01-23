using Microsoft.EntityFrameworkCore;
using KelvinTawiah.FlashCards.Data;
using KelvinTawiah.FlashCards.Entities;
using KelvinTawiah.FlashCards.Services;

namespace KelvinTawiah.FlashCards.UI;

public class MainMenu
{
    private readonly FlashcardsDbContext _context;

    public MainMenu(FlashcardsDbContext context)
    {
        _context = context;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== FLASHCARDS - MAIN MENU ===\n");

            var stacks = await _context.Stacks
                .Include(s => s.Flashcards)
                .OrderBy(s => s.Name)
                .ToListAsync();

            if (stacks.Any())
            {
                Console.WriteLine("Your Stacks:");
                for (int i = 0; i < stacks.Count; i++)
                {
                    var stack = stacks[i];
                    Console.WriteLine($"{i + 1}. {stack.Name} ({stack.Flashcards.Count} cards)");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("No stacks yet. Create one to get started!\n");
            }

            Console.WriteLine("C - Create new stack");
            Console.WriteLine("D - Delete a stack");
            if (stacks.Any())
            {
                Console.WriteLine("S - Study All Stacks");
                Console.WriteLine($"1-{stacks.Count} - Manage specific stack");
            }
            Console.WriteLine("Q - Quit");
            Console.Write("\nChoice: ");

            var choice = Console.ReadLine()?.Trim().ToUpper();

            switch (choice)
            {
                case "Q":
                    return;
                case "C":
                    await CreateStackAsync();
                    break;
                case "D":
                    await DeleteStackAsync(stacks);
                    break;
                case "S":
                    if (stacks.Any())
                    {
                        await StudyAllStacksAsync();
                    }
                    else
                    {
                        Console.WriteLine("\nNo stacks available to study. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                default:
                    if (int.TryParse(choice, out int stackIndex) && stackIndex >= 1 && stackIndex <= stacks.Count)
                    {
                        var selectedStack = stacks[stackIndex - 1];
                        var stackMenu = new StackMenu(_context, selectedStack.Id);
                        await stackMenu.ShowAsync();
                    }
                    else
                    {
                        Console.WriteLine("\nInvalid choice. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
            }
        }
    }

    private async Task CreateStackAsync()
    {
        Console.Write("\nEnter stack name: ");
        var name = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Stack name cannot be empty. Press any key to continue...");
            Console.ReadKey();
            return;
        }

        var now = DateTime.UtcNow;
        var stack = new Stack
        {
            Name = name,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Stacks.Add(stack);
        await _context.SaveChangesAsync();

        Console.WriteLine($"\nStack '{name}' created successfully! Press any key to continue...");
        Console.ReadKey();
    }

    private async Task DeleteStackAsync(List<Stack> stacks)
    {
        if (!stacks.Any())
        {
            Console.WriteLine("\nNo stacks to delete. Press any key to continue...");
            Console.ReadKey();
            return;
        }

        Console.Write("\nEnter stack number to delete (or 0 to cancel): ");
        if (int.TryParse(Console.ReadLine(), out int index))
        {
            if (index == 0)
            {
                return; // Cancel
            }
            else if (index >= 1 && index <= stacks.Count)
            {
                var stack = stacks[index - 1];
                Console.Write($"Are you sure you want to delete '{stack.Name}' and all its flashcards? (Y/N): ");
                var confirm = Console.ReadLine()?.Trim().ToUpper();

                if (confirm == "Y")
                {
                    _context.Stacks.Remove(stack);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"\nStack '{stack.Name}' deleted successfully! Press any key to continue...");
                }
                else
                {
                    Console.WriteLine("\nDeletion cancelled. Press any key to continue...");
                }
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Invalid stack number. Press any key to continue...");
                Console.ReadKey();
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Press any key to continue...");
            Console.ReadKey();
        }
    }

    private async Task StudyAllStacksAsync()
    {
        var allFlashcards = await _context.Flashcards
            .Include(f => f.Stack)
            .OrderBy(f => f.StackId)
            .ThenBy(f => f.Id)
            .ToListAsync();

        if (!allFlashcards.Any())
        {
            Console.WriteLine("\nNo flashcards to study. Press any key to continue...");
            Console.ReadKey();
            return;
        }

        var studySession = new StudySessionManager(_context);
        await studySession.StudyFlashcardsAsync(allFlashcards, null);
    }
}
