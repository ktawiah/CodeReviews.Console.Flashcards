using KelvinTawiah.FlashCards.DTOs;
using KelvinTawiah.FlashCards.Models;

namespace KelvinTawiah.FlashCards.Mappers;

public static class StudySessionMapper
{
    public static StudySessionDto ToDto(StudySession studySession)
    {
        return new StudySessionDto
        {
            StudiedAt = studySession.StudiedAt,
            Total = studySession.Total,
            AgainCount = studySession.AgainCount,
            HardCount = studySession.HardCount,
            GoodCount = studySession.GoodCount,
            EasyCount = studySession.EasyCount,
            Score = studySession.Score
        };
    }
}
