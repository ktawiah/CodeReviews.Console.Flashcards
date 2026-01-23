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
