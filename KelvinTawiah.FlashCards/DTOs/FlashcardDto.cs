namespace KelvinTawiah.FlashCards.DTOs;

public class FlashcardDto
{
    public int DisplayId { get; set; }
    public string Front { get; set; } = string.Empty;
    public string Back { get; set; } = string.Empty;
    public string? Tag { get; set; }
    public int Familiarity { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public int ReviewCount { get; set; }
}
