namespace KelvinTawiah.FlashCards.DTOs;

public class FlashcardDto
{
    public int DisplayId { get; set; }
    public required string Front { get; set; }
    public required string Back { get; set; }
    public string? Tag { get; set; }
    public int Familiarity { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public int ReviewCount { get; set; }
}
