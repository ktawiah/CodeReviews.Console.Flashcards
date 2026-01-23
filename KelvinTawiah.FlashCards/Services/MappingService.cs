using KelvinTawiah.FlashCards.Entities;
using KelvinTawiah.FlashCards.DTOs;

namespace KelvinTawiah.FlashCards.Services;

public static class MappingService
{
    public static StackDto ToDto(Stack stack)
    {
        var flashcardDtos = stack.Flashcards
            .OrderBy(f => f.Id)
            .Select((f, index) => new FlashcardDto
            {
                DisplayId = index + 1,
                Front = f.Front,
                Back = f.Back,
                Tag = f.Tag,
                Familiarity = f.Familiarity,
                ReviewedAt = f.ReviewedAt,
                ReviewCount = f.ReviewCount
            })
            .ToList();

        return new StackDto
        {
            Id = stack.Id,
            Name = stack.Name,
            CreatedAt = stack.CreatedAt,
            UpdatedAt = stack.UpdatedAt,
            Flashcards = flashcardDtos
        };
    }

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

    public static StudySessionDto ToDto(StudySession session)
    {
        return new StudySessionDto
        {
            StudiedAt = session.StudiedAt,
            Total = session.Total,
            AgainCount = session.AgainCount,
            HardCount = session.HardCount,
            GoodCount = session.GoodCount,
            EasyCount = session.EasyCount,
            Score = session.Score
        };
    }
}
