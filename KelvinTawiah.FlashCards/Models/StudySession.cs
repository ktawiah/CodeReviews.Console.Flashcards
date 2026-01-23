namespace KelvinTawiah.FlashCards.Models;

public class StudySession
{
    public int Id { get; set; }
    public int StackId { get; set; }
    public DateTime StudiedAt { get; set; }
    public int Total { get; set; }
    public int AgainCount { get; set; }
    public int HardCount { get; set; }
    public int GoodCount { get; set; }
    public int EasyCount { get; set; }
    public decimal Score { get; set; }
    
    // Navigation property
    public Stack Stack { get; set; } = null!;
}
