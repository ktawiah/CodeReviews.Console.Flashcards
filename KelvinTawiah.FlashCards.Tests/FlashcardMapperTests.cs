using KelvinTawiah.FlashCards.DTOs;
using KelvinTawiah.FlashCards.Mappers;
using KelvinTawiah.FlashCards.Models;

namespace KelvinTawiah.FlashCards.Tests;

public class FlashcardMapperTests
{
    [Fact]
    public void ToDto_ShouldMapAllProperties()
    {
        // Arrange
        var flashcard = new Flashcard
        {
            Id = 1,
            StackId = 1,
            Front = "Question?",
            Back = "Answer!",
            Tag = "Math",
            Familiarity = 3,
            ReviewedAt = new DateTime(2026, 1, 20),
            ReviewCount = 5
        };

        // Act
        var dto = FlashcardMapper.ToDto(flashcard, 42);

        // Assert
        Assert.Equal(42, dto.DisplayId);
        Assert.Equal("Question?", dto.Front);
        Assert.Equal("Answer!", dto.Back);
        Assert.Equal("Math", dto.Tag);
        Assert.Equal(3, dto.Familiarity);
        Assert.Equal(new DateTime(2026, 1, 20), dto.ReviewedAt);
        Assert.Equal(5, dto.ReviewCount);
    }

    [Fact]
    public void ToDto_ShouldNotIncludeStackId()
    {
        // Arrange
        var flashcard = new Flashcard
        {
            Id = 1,
            StackId = 999,
            Front = "Front",
            Back = "Back"
        };

        // Act
        var dto = FlashcardMapper.ToDto(flashcard, 1);

        // Assert - DTO should not have StackId property
        var dtoType = typeof(FlashcardDto);
        Assert.Null(dtoType.GetProperty("StackId"));
    }
}
