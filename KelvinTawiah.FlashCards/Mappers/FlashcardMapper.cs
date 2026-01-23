using KelvinTawiah.FlashCards.DTOs;
using KelvinTawiah.FlashCards.Models;

namespace KelvinTawiah.FlashCards.Mappers;

public static class FlashcardMapper
{
    public static FlashcardDto ToDto(Flashcard flashcard, int displayId)
    {
        return new FlashcardDto
        {
            DisplayId = displayId,
            Front = flashcard.Front,
            Back = flashcard.Back,
            Tag = flashcard.Tag,
            Familiarity = flashcard.Familiarity,
            ReviewedAt = flashcard.ReviewedAt,
            ReviewCount = flashcard.ReviewCount
        };
    }
}
