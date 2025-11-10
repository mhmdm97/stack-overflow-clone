using StackOverflowClone.Application.DTOs;
using StackOverflowClone.Core.Entities;

namespace StackOverflowClone.API.Helpers;

public static class MappingExtensions
{
    public static UserDto ToDto(this User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Reputation = user.Reputation,
            CreatedAt = user.CreatedAt
        };
    }

    public static TagDto ToDto(this Tag tag)
    {
        return new TagDto
        {
            Id = tag.Id,
            Name = tag.Name,
            Count = tag.Count
        };
    }

    public static QuestionSummaryDto ToSummaryDto(this Question question)
    {
        return new QuestionSummaryDto
        {
            Id = question.Id,
            Title = question.Title,
            Body = question.Body.Length > 300 ? question.Body.Substring(0, 300) + "..." : question.Body,
            Author = question.Author.ToDto(),
            CreatedAt = question.CreatedAt,
            UpdatedAt = question.UpdatedAt,
            Votes = question.Votes,
            ViewCount = question.ViewCount,
            AnswerCount = question.Answers?.Count ?? 0,
            Tags = question.QuestionTags?.Select(qt => qt.Tag.ToDto()).ToList() ?? new List<TagDto>()
        };
    }

    public static QuestionDetailDto ToDetailDto(this Question question)
    {
        return new QuestionDetailDto
        {
            Id = question.Id,
            Title = question.Title,
            Body = question.Body,
            Author = question.Author.ToDto(),
            CreatedAt = question.CreatedAt,
            UpdatedAt = question.UpdatedAt,
            Votes = question.Votes,
            ViewCount = question.ViewCount,
            AnswerCount = question.Answers?.Count ?? 0,
            Tags = question.QuestionTags?.Select(qt => qt.Tag.ToDto()).ToList() ?? new List<TagDto>(),
            Answers = question.Answers?
                .OrderByDescending(a => a.IsAccepted)
                .ThenByDescending(a => a.Votes)
                .Select(a => a.ToDto())
                .ToList() ?? new List<AnswerDto>()
        };
    }

    public static AnswerDto ToDto(this Answer answer)
    {
        return new AnswerDto
        {
            Id = answer.Id,
            QuestionId = answer.QuestionId,
            Body = answer.Body,
            Author = answer.Author.ToDto(),
            CreatedAt = answer.CreatedAt,
            UpdatedAt = answer.UpdatedAt,
            Votes = answer.Votes,
            IsAccepted = answer.IsAccepted
        };
    }

    public static AnswerSummaryDto ToSummaryDto(this Answer answer)
    {
        return new AnswerSummaryDto
        {
            Id = answer.Id,
            Body = answer.Body.Length > 200 ? answer.Body.Substring(0, 200) + "..." : answer.Body,
            QuestionId = answer.QuestionId,
            QuestionTitle = answer.Question?.Title ?? "",
            CreatedAt = answer.CreatedAt,
            Votes = answer.Votes,
            IsAccepted = answer.IsAccepted
        };
    }
}
