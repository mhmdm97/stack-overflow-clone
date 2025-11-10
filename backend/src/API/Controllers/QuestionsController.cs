using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflowClone.API.Helpers;
using StackOverflowClone.Application.DTOs;
using StackOverflowClone.Core.Entities;
using StackOverflowClone.Core.Interfaces;
using System.Security.Claims;

namespace StackOverflowClone.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public QuestionsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/questions?page=1&pageSize=20&sortBy=votes&searchTerm=&tags=
    [HttpGet]
    public async Task<ActionResult<QuestionListResponse>> GetQuestions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? tags = null)
    {
        var tagList = string.IsNullOrWhiteSpace(tags)
            ? null
            : tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

        var (questions, totalCount) = await _unitOfWork.Questions.GetQuestionsAsync(
            page, pageSize, sortBy, searchTerm, tagList);

        var response = new QuestionListResponse
        {
            Questions = questions.Select(q => q.ToSummaryDto()).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return Ok(response);
    }

    // GET: api/questions/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<QuestionDetailDto>> GetQuestion(Guid id)
    {
        var question = await _unitOfWork.Questions.GetQuestionWithDetailsAsync(id);

        if (question == null)
        {
            return NotFound(new { message = "Question not found" });
        }

        // Increment view count
        await _unitOfWork.Questions.IncrementViewCountAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return Ok(question.ToDetailDto());
    }

    // POST: api/questions
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<QuestionDetailDto>> CreateQuestion([FromBody] CreateQuestionDto dto)
    {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized(new { message = "User email not found" });
        }

        var user = await _unitOfWork.Users.GetByEmailAsync(userEmail);
        if (user == null)
        {
            return Unauthorized(new { message = "User not found" });
        }

        // Create question
        var question = new Question
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Body = dto.Body,
            AuthorId = user.Id,
            CreatedAt = DateTime.UtcNow,
            Votes = 0,
            ViewCount = 0
        };

        await _unitOfWork.Questions.AddAsync(question);

        // Handle tags
        if (dto.Tags != null && dto.Tags.Any())
        {
            foreach (var tagName in dto.Tags)
            {
                var tag = await _unitOfWork.Tags.GetByNameAsync(tagName);
                if (tag == null)
                {
                    tag = new Tag
                    {
                        Id = Guid.NewGuid(),
                        Name = tagName.ToLower(),
                        Count = 0
                    };
                    await _unitOfWork.Tags.AddAsync(tag);
                }

                tag.Count++;

                var questionTag = new QuestionTag
                {
                    QuestionId = question.Id,
                    TagId = tag.Id
                };

                await _unitOfWork.SaveChangesAsync();
            }
        }

        await _unitOfWork.SaveChangesAsync();

        // Fetch the created question with all details
        var createdQuestion = await _unitOfWork.Questions.GetQuestionWithDetailsAsync(question.Id);

        return CreatedAtAction(nameof(GetQuestion), new { id = question.Id }, createdQuestion!.ToDetailDto());
    }

    // GET: api/questions/search?q=keyword&tags=tag1,tag2
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<QuestionSummaryDto>>> SearchQuestions(
        [FromQuery] string? q = null,
        [FromQuery] string? tags = null)
    {
        var tagList = string.IsNullOrWhiteSpace(tags)
            ? null
            : tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

        var questions = await _unitOfWork.Questions.SearchQuestionsAsync(q ?? "", tagList);

        return Ok(questions.Select(q => q.ToSummaryDto()));
    }

    // PUT: api/questions/{id}/vote
    [HttpPut("{id}/vote")]
    [Authorize]
    public async Task<ActionResult<VoteResultDto>> VoteQuestion(Guid id, [FromBody] VoteDto voteDto)
    {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized(new { message = "User email not found" });
        }

        var user = await _unitOfWork.Users.GetByEmailAsync(userEmail);
        if (user == null)
        {
            return Unauthorized(new { message = "User not found" });
        }

        var question = await _unitOfWork.Questions.GetByIdAsync(id);
        if (question == null)
        {
            return NotFound(new { message = "Question not found" });
        }

        // Check if user already voted
        var existingVote = await _unitOfWork.Votes.GetVoteAsync(user.Id, id, VoteTargetType.Question);

        if (existingVote != null)
        {
            // Update existing vote
            if ((int)existingVote.VoteType == voteDto.VoteType)
            {
                // Remove vote if clicking the same vote
                question.Votes -= (int)existingVote.VoteType;
                await _unitOfWork.Votes.DeleteAsync(existingVote);
            }
            else
            {
                // Change vote
                question.Votes -= (int)existingVote.VoteType;
                question.Votes += voteDto.VoteType;
                existingVote.VoteType = voteDto.VoteType == 1 ? VoteType.Up : VoteType.Down;
                await _unitOfWork.Votes.UpdateAsync(existingVote);
            }
        }
        else
        {
            // Create new vote
            var vote = new Vote
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TargetId = id,
                TargetType = VoteTargetType.Question,
                VoteType = voteDto.VoteType == 1 ? VoteType.Up : VoteType.Down,
                CreatedAt = DateTime.UtcNow
            };

            question.Votes += voteDto.VoteType;
            await _unitOfWork.Votes.AddAsync(vote);
        }

        await _unitOfWork.Questions.UpdateAsync(question);
        await _unitOfWork.SaveChangesAsync();

        return Ok(new VoteResultDto
        {
            TotalVotes = question.Votes,
            Message = "Vote registered successfully"
        });
    }
}
