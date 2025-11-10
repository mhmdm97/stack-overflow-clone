namespace StackOverflowClone.Application.DTOs;

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int Reputation { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserProfileDto : UserDto
{
    public int QuestionCount { get; set; }
    public int AnswerCount { get; set; }
    public List<QuestionSummaryDto> RecentQuestions { get; set; } = new();
    public List<AnswerSummaryDto> RecentAnswers { get; set; } = new();
}
