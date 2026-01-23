namespace KelvinTawiah.FlashCards.DTOs;

public class StackDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<FlashcardDto> Flashcards { get; set; } = new();
}
