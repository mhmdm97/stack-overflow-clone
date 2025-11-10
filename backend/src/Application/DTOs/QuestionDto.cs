namespace StackOverflowClone.Application.DTOs;

public class QuestionSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public UserDto Author { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int Votes { get; set; }
    public int ViewCount { get; set; }
    public int AnswerCount { get; set; }
    public List<TagDto> Tags { get; set; } = new();
}

public class QuestionDetailDto : QuestionSummaryDto
{
    public List<AnswerDto> Answers { get; set; } = new();
}

public class CreateQuestionDto
{
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
}

public class QuestionListResponse
{
    public List<QuestionSummaryDto> Questions { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}
