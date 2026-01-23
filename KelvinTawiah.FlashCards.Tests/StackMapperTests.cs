using KelvinTawiah.FlashCards.DTOs;
using KelvinTawiah.FlashCards.Mappers;
using KelvinTawiah.FlashCards.Models;

namespace KelvinTawiah.FlashCards.Tests;

public class StackMapperTests
{
    [Fact]
    public void ToDto_ShouldMapStackMetadata()
    {
        // Arrange
        var stack = new Stack
        {
            Id = 1,
            Name = "Math Stack",
            CreatedAt = new DateTime(2026, 1, 15),
            UpdatedAt = new DateTime(2026, 1, 20),
            Flashcards = new List<Flashcard>()
        };

        // Act
        var dto = StackMapper.ToDto(stack);

        // Assert
        Assert.Equal(1, dto.Id);
        Assert.Equal("Math Stack", dto.Name);
        Assert.Equal(new DateTime(2026, 1, 15), dto.CreatedAt);
        Assert.Equal(new DateTime(2026, 1, 20), dto.UpdatedAt);
    }

    [Fact]
    public void ToDto_ShouldMapFlashcardsWithDisplayIdStartingAt1()
    {
        // Arrange
        var stack = new Stack
        {
            Id = 1,
            Name = "Test Stack",
            Flashcards = new List<Flashcard>
            {
                new Flashcard { Id = 10, Front = "Q1", Back = "A1" },
                new Flashcard { Id = 20, Front = "Q2", Back = "A2" },
                new Flashcard { Id = 30, Front = "Q3", Back = "A3" }
            }
        };

        // Act
        var dto = StackMapper.ToDto(stack);

        // Assert
        Assert.Equal(3, dto.Flashcards.Count);
        Assert.Equal(1, dto.Flashcards[0].DisplayId);
        Assert.Equal(2, dto.Flashcards[1].DisplayId);
        Assert.Equal(3, dto.Flashcards[2].DisplayId);
    }

    [Fact]
    public void ToDto_ShouldHaveNoGapsInDisplayIds()
    {
        // Arrange - IDs with gaps
        var stack = new Stack
        {
            Id = 1,
            Name = "Test Stack",
            Flashcards = new List<Flashcard>
            {
                new Flashcard { Id = 1, Front = "Q1", Back = "A1" },
                new Flashcard { Id = 5, Front = "Q2", Back = "A2" },
                new Flashcard { Id = 100, Front = "Q3", Back = "A3" }
            }
        };

        // Act
        var dto = StackMapper.ToDto(stack);

        // Assert - DisplayIds should be 1, 2, 3 (no gaps)
        Assert.Equal(1, dto.Flashcards[0].DisplayId);
        Assert.Equal(2, dto.Flashcards[1].DisplayId);
        Assert.Equal(3, dto.Flashcards[2].DisplayId);
    }

    [Fact]
    public void ToDto_ShouldHandleEmptyFlashcardList()
    {
        // Arrange
        var stack = new Stack
        {
            Id = 1,
            Name = "Empty Stack",
            Flashcards = new List<Flashcard>()
        };

        // Act
        var dto = StackMapper.ToDto(stack);

        // Assert
        Assert.Empty(dto.Flashcards);
    }
}
