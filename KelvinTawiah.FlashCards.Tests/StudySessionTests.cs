using Microsoft.EntityFrameworkCore;
using KelvinTawiah.FlashCards.Data;
using KelvinTawiah.FlashCards.Models;
using KelvinTawiah.FlashCards.Services;

namespace KelvinTawiah.FlashCards.Tests;

public class StudySessionTests
{
    private FlashcardsDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<FlashcardsDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new FlashcardsDbContext(options);
    }

    [Fact]
    public async Task RecordStudySessionAsync_InsertsNewStudySession()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new StudySessionService(context);

        var stack = new Stack
        {
            Name = "Test Stack",
            CreatedAt = DateTime.UtcNow
        };
        context.Stacks.Add(stack);
        await context.SaveChangesAsync();

        // Act
        var result = await service.RecordStudySessionAsync(
            stackId: stack.Id,
            total: 10,
            againCount: 2,
            hardCount: 3,
            goodCount: 4,
            easyCount: 1,
            score: 75.5m
        );

        // Assert
        Assert.NotNull(result);
        Assert.Equal(stack.Id, result.StackId);
        Assert.Equal(10, result.Total);
        Assert.Equal(2, result.AgainCount);
        Assert.Equal(3, result.HardCount);
        Assert.Equal(4, result.GoodCount);
        Assert.Equal(1, result.EasyCount);
        Assert.Equal(75.5m, result.Score);
        Assert.True(result.StudiedAt <= DateTime.UtcNow);
        Assert.True(result.StudiedAt >= DateTime.UtcNow.AddSeconds(-5));

        var savedSession = await context.StudySessions.FindAsync(result.Id);
        Assert.NotNull(savedSession);
    }

    [Fact]
    public async Task RecordStudySessionAsync_StoresDateTimeInUtc()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new StudySessionService(context);

        var stack = new Stack
        {
            Name = "Test Stack",
            CreatedAt = DateTime.UtcNow
        };
        context.Stacks.Add(stack);
        await context.SaveChangesAsync();

        // Act
        var result = await service.RecordStudySessionAsync(
            stackId: stack.Id,
            total: 5,
            againCount: 0,
            hardCount: 0,
            goodCount: 5,
            easyCount: 0,
            score: 100m
        );

        // Assert
        Assert.Equal(DateTimeKind.Utc, result.StudiedAt.Kind);
    }

    [Fact]
    public async Task CascadeDelete_DeletesStudySessionsWhenStackIsDeleted()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new StudySessionService(context);

        var stack = new Stack
        {
            Name = "Test Stack",
            CreatedAt = DateTime.UtcNow
        };
        context.Stacks.Add(stack);
        await context.SaveChangesAsync();

        // Create multiple study sessions
        await service.RecordStudySessionAsync(stack.Id, 10, 2, 3, 4, 1, 75.5m);
        await service.RecordStudySessionAsync(stack.Id, 8, 1, 2, 4, 1, 80.0m);
        
        var sessionCountBefore = await context.StudySessions.CountAsync(ss => ss.StackId == stack.Id);
        Assert.Equal(2, sessionCountBefore);

        // Act - Delete the stack
        context.Stacks.Remove(stack);
        await context.SaveChangesAsync();

        // Assert - Study sessions should be cascade deleted
        var sessionCountAfter = await context.StudySessions.CountAsync(ss => ss.StackId == stack.Id);
        Assert.Equal(0, sessionCountAfter);
    }

    [Fact]
    public async Task StudySession_IsInsertOnly_NoUpdateMethod()
    {
        // This test verifies that the StudySessionService only has insert functionality
        // and no update or delete methods are exposed
        
        var serviceType = typeof(StudySessionService);
        var methods = serviceType.GetMethods()
            .Where(m => m.DeclaringType == serviceType)
            .Select(m => m.Name)
            .ToList();

        // Assert only insert method exists
        Assert.Contains("RecordStudySessionAsync", methods);
        Assert.DoesNotContain("UpdateStudySessionAsync", methods);
        Assert.DoesNotContain("DeleteStudySessionAsync", methods);
        Assert.DoesNotContain("UpdateAsync", methods);
        Assert.DoesNotContain("DeleteAsync", methods);
    }

    [Fact]
    public async Task RecordStudySessionAsync_AllowsMultipleSessionsPerStack()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new StudySessionService(context);

        var stack = new Stack
        {
            Name = "Test Stack",
            CreatedAt = DateTime.UtcNow
        };
        context.Stacks.Add(stack);
        await context.SaveChangesAsync();

        // Act - Record multiple sessions
        var session1 = await service.RecordStudySessionAsync(stack.Id, 10, 2, 3, 4, 1, 75.5m);
        var session2 = await service.RecordStudySessionAsync(stack.Id, 8, 1, 2, 4, 1, 80.0m);
        var session3 = await service.RecordStudySessionAsync(stack.Id, 12, 3, 4, 3, 2, 70.0m);

        // Assert
        var allSessions = await context.StudySessions
            .Where(ss => ss.StackId == stack.Id)
            .ToListAsync();
        
        Assert.Equal(3, allSessions.Count);
        Assert.Contains(allSessions, s => s.Id == session1.Id);
        Assert.Contains(allSessions, s => s.Id == session2.Id);
        Assert.Contains(allSessions, s => s.Id == session3.Id);
    }

    [Fact]
    public async Task RecordStudySessionAsync_ThrowsException_WhenStackIdIsInvalid()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new StudySessionService(context);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RecordStudySessionAsync(0, 10, 2, 3, 4, 1, 75.5m));
    }

    [Fact]
    public async Task RecordStudySessionAsync_ThrowsException_WhenCountIsNegative()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new StudySessionService(context);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RecordStudySessionAsync(1, 10, -1, 3, 4, 1, 75.5m));
    }

    [Fact]
    public async Task RecordStudySessionAsync_ThrowsException_WhenSumExceedsTotal()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new StudySessionService(context);

        // Act & Assert - Sum (2+3+4+2=11) exceeds total (10)
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RecordStudySessionAsync(1, 10, 2, 3, 4, 2, 75.5m));
    }

    [Fact]
    public async Task RecordStudySessionAsync_ThrowsException_WhenScoreIsOutOfRange()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new StudySessionService(context);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RecordStudySessionAsync(1, 10, 2, 3, 4, 1, 150m));
    }
}
