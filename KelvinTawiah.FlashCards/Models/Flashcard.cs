namespace KelvinTawiah.FlashCards.Models;

public class Flashcard
{
    public int Id { get; set; }
    public int StackId { get; set; }
    public string Front { get; set; } = string.Empty;
    public string Back { get; set; } = string.Empty;
    public string? Tag { get; set; }
    public int Familiarity { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
    public int ReviewCount { get; set; } = 0;
    public Stack Stack { get; set; } = null!;
}
