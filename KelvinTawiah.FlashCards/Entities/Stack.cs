namespace KelvinTawiah.FlashCards.Entities;

public class Stack
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<Flashcard> Flashcards { get; set; } = new List<Flashcard>();
    public ICollection<StudySession> StudySessions { get; set; } = new List<StudySession>();
}
