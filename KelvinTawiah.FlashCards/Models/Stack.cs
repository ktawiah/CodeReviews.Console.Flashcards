namespace KelvinTawiah.FlashCards.Models;

public class Stack
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation property
    public ICollection<StudySession> StudySessions { get; set; } = new List<StudySession>();
}
