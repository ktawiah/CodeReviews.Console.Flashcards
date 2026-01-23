namespace KelvinTawiah.FlashCards.Entities;

public class Flashcard
{
    public int Id { get; set; }
    public int StackId { get; set; }
    public required string Front { get; set; }
    public required string Back { get; set; }
    public string? Tag { get; set; }
    public int Familiarity { get; set; } = 0;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public int ReviewCount { get; set; } = 0;

    public Stack Stack { get; set; } = null!;
}
