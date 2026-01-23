using KelvinTawiah.FlashCards.DTOs;
using KelvinTawiah.FlashCards.Mappers;
using KelvinTawiah.FlashCards.Models;

namespace KelvinTawiah.FlashCards.Tests;

public class StudySessionMapperTests
{
    [Fact]
    public void ToDto_ShouldMapAllProperties()
    {
        // Arrange
        var studySession = new StudySession
        {
            Id = 1,
            StackId = 1,
            StudiedAt = new DateTime(2026, 1, 23, 10, 30, 0),
            Total = 10,
            AgainCount = 1,
            HardCount = 2,
            GoodCount = 5,
            EasyCount = 2,
            Score = 85
        };

        // Act
        var dto = StudySessionMapper.ToDto(studySession);

        // Assert
        Assert.Equal(new DateTime(2026, 1, 23, 10, 30, 0), dto.StudiedAt);
        Assert.Equal(10, dto.Total);
        Assert.Equal(1, dto.AgainCount);
        Assert.Equal(2, dto.HardCount);
        Assert.Equal(5, dto.GoodCount);
        Assert.Equal(2, dto.EasyCount);
        Assert.Equal(85, dto.Score);
    }

    [Fact]
    public void ToDto_ShouldHaveAllRequiredProperties()
    {
        // Arrange & Act
        var dtoType = typeof(StudySessionDto);
        
        // Assert - Verify all required properties exist
        Assert.NotNull(dtoType.GetProperty("StudiedAt"));
        Assert.NotNull(dtoType.GetProperty("Total"));
        Assert.NotNull(dtoType.GetProperty("AgainCount"));
        Assert.NotNull(dtoType.GetProperty("HardCount"));
        Assert.NotNull(dtoType.GetProperty("GoodCount"));
        Assert.NotNull(dtoType.GetProperty("EasyCount"));
        Assert.NotNull(dtoType.GetProperty("Score"));
    }
}
