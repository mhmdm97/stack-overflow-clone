namespace StackOverflowClone.Core.Entities;

public class Answer
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public string Body { get; set; } = string.Empty;
    public Guid AuthorId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public int Votes { get; set; } = 0;
    public bool IsAccepted { get; set; } = false;

    // Navigation properties
    public Question Question { get; set; } = null!;
    public User Author { get; set; } = null!;
    public ICollection<Vote> AnswerVotes { get; set; } = new List<Vote>();
}
