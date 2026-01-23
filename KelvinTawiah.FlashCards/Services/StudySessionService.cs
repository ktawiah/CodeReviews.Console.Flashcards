using KelvinTawiah.FlashCards.Data;
using KelvinTawiah.FlashCards.Models;

namespace KelvinTawiah.FlashCards.Services;

public class StudySessionService
{
    private readonly FlashcardsDbContext _context;

    public StudySessionService(FlashcardsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Records a study session. Insert-only operation - no updates or deletes allowed.
    /// </summary>
    public async Task<StudySession> RecordStudySessionAsync(
        int stackId,
        int total,
        int againCount,
        int hardCount,
        int goodCount,
        int easyCount,
        decimal score)
    {
        // Validate input parameters
        if (stackId <= 0)
            throw new ArgumentException("Stack ID must be greater than zero.", nameof(stackId));
        
        if (total < 0)
            throw new ArgumentException("Total must be non-negative.", nameof(total));
        
        if (againCount < 0)
            throw new ArgumentException("Again count must be non-negative.", nameof(againCount));
        
        if (hardCount < 0)
            throw new ArgumentException("Hard count must be non-negative.", nameof(hardCount));
        
        if (goodCount < 0)
            throw new ArgumentException("Good count must be non-negative.", nameof(goodCount));
        
        if (easyCount < 0)
            throw new ArgumentException("Easy count must be non-negative.", nameof(easyCount));
        
        var sumOfCounts = againCount + hardCount + goodCount + easyCount;
        if (sumOfCounts > total)
            throw new ArgumentException($"Sum of counts ({sumOfCounts}) cannot exceed total ({total}).");
        
        if (score < 0 || score > 100)
            throw new ArgumentException("Score must be between 0 and 100.", nameof(score));

        var studySession = new StudySession
        {
            StackId = stackId,
            StudiedAt = DateTime.UtcNow,
            Total = total,
            AgainCount = againCount,
            HardCount = hardCount,
            GoodCount = goodCount,
            EasyCount = easyCount,
            Score = score
        };

        _context.StudySessions.Add(studySession);
        await _context.SaveChangesAsync();

        return studySession;
    }
}
