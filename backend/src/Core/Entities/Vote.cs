namespace StackOverflowClone.Core.Entities;

public class Vote
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid TargetId { get; set; }
    public VoteTargetType TargetType { get; set; }
    public VoteType VoteType { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;
}

public enum VoteTargetType
{
    Question,
    Answer
}

public enum VoteType
{
    Down = -1,
    Up = 1
}
