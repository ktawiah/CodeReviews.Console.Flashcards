namespace KelvinTawiah.FlashCards.Models;

public class StudySession
{
    public int Id { get; set; }
    public int StackId { get; set; }
    public DateTime StudiedAt { get; set; } = DateTime.UtcNow;
    public int Total { get; set; }
    public int AgainCount { get; set; }
    public int HardCount { get; set; }
    public int GoodCount { get; set; }
    public int EasyCount { get; set; }
    public int Score { get; set; }
    public Stack Stack { get; set; } = null!;
}
