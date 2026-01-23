namespace KelvinTawiah.FlashCards.DTOs;

public class StudySessionDto
{
    public DateTime StudiedAt { get; set; }
    public int Total { get; set; }
    public int AgainCount { get; set; }
    public int HardCount { get; set; }
    public int GoodCount { get; set; }
    public int EasyCount { get; set; }
    public double Score { get; set; }
}
