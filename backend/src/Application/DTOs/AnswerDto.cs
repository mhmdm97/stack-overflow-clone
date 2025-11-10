namespace StackOverflowClone.Application.DTOs;

public class AnswerDto
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public string Body { get; set; } = string.Empty;
    public UserDto Author { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int Votes { get; set; }
    public bool IsAccepted { get; set; }
}

public class AnswerSummaryDto
{
    public Guid Id { get; set; }
    public string Body { get; set; } = string.Empty;
    public Guid QuestionId { get; set; }
    public string QuestionTitle { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int Votes { get; set; }
    public bool IsAccepted { get; set; }
}

public class CreateAnswerDto
{
    public string Body { get; set; } = string.Empty;
}
