using KelvinTawiah.FlashCards.DTOs;
using KelvinTawiah.FlashCards.Models;

namespace KelvinTawiah.FlashCards.Mappers;

public static class StackMapper
{
    public static StackDto ToDto(Stack stack)
    {
        var dto = new StackDto
        {
            Id = stack.Id,
            Name = stack.Name,
            CreatedAt = stack.CreatedAt,
            UpdatedAt = stack.UpdatedAt,
            Flashcards = new List<FlashcardDto>()
        };

        // Map flashcards with DisplayId starting at 1 and no gaps
        int displayId = 1;
        foreach (var flashcard in stack.Flashcards.OrderBy(f => f.Id))
        {
            dto.Flashcards.Add(FlashcardMapper.ToDto(flashcard, displayId++));
        }

        return dto;
    }
}
