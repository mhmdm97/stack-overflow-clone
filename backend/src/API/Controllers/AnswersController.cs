using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflowClone.API.Helpers;
using StackOverflowClone.Application.DTOs;
using StackOverflowClone.Core.Entities;
using StackOverflowClone.Core.Interfaces;
using System.Security.Claims;

namespace StackOverflowClone.API.Controllers;

[ApiController]
[Route("api/questions/{questionId}/[controller]")]
public class AnswersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public AnswersController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // POST: api/questions/{questionId}/answers
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<AnswerDto>> CreateAnswer(Guid questionId, [FromBody] CreateAnswerDto dto)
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

        var question = await _unitOfWork.Questions.GetByIdAsync(questionId);
        if (question == null)
        {
            return NotFound(new { message = "Question not found" });
        }

        var answer = new Answer
        {
            Id = Guid.NewGuid(),
            QuestionId = questionId,
            Body = dto.Body,
            AuthorId = user.Id,
            CreatedAt = DateTime.UtcNow,
            Votes = 0,
            IsAccepted = false
        };

        await _unitOfWork.Answers.AddAsync(answer);
        await _unitOfWork.SaveChangesAsync();

        var createdAnswer = await _unitOfWork.Answers.GetAnswerWithDetailsAsync(answer.Id);

        return CreatedAtAction(nameof(GetAnswer), new { questionId, id = answer.Id }, createdAnswer!.ToDto());
    }

    // GET: api/questions/{questionId}/answers/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<AnswerDto>> GetAnswer(Guid questionId, Guid id)
    {
        var answer = await _unitOfWork.Answers.GetAnswerWithDetailsAsync(id);

        if (answer == null || answer.QuestionId != questionId)
        {
            return NotFound(new { message = "Answer not found" });
        }

        return Ok(answer.ToDto());
    }
}

[ApiController]
[Route("api/[controller]")]
public class AnswerVotesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public AnswerVotesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // PUT: api/answervotes/{id}/vote
    [HttpPut("{id}/vote")]
    [Authorize]
    public async Task<ActionResult<VoteResultDto>> VoteAnswer(Guid id, [FromBody] VoteDto voteDto)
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

        var answer = await _unitOfWork.Answers.GetByIdAsync(id);
        if (answer == null)
        {
            return NotFound(new { message = "Answer not found" });
        }

        // Check if user already voted
        var existingVote = await _unitOfWork.Votes.GetVoteAsync(user.Id, id, VoteTargetType.Answer);

        if (existingVote != null)
        {
            // Update existing vote
            if ((int)existingVote.VoteType == voteDto.VoteType)
            {
                // Remove vote if clicking the same vote
                answer.Votes -= (int)existingVote.VoteType;
                await _unitOfWork.Votes.DeleteAsync(existingVote);
            }
            else
            {
                // Change vote
                answer.Votes -= (int)existingVote.VoteType;
                answer.Votes += voteDto.VoteType;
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
                TargetType = VoteTargetType.Answer,
                VoteType = voteDto.VoteType == 1 ? VoteType.Up : VoteType.Down,
                CreatedAt = DateTime.UtcNow
            };

            answer.Votes += voteDto.VoteType;
            await _unitOfWork.Votes.AddAsync(vote);
        }

        await _unitOfWork.Answers.UpdateAsync(answer);
        await _unitOfWork.SaveChangesAsync();

        return Ok(new VoteResultDto
        {
            TotalVotes = answer.Votes,
            Message = "Vote registered successfully"
        });
    }

    // PUT: api/answervotes/{id}/accept
    [HttpPut("{id}/accept")]
    [Authorize]
    public async Task<ActionResult<AnswerDto>> AcceptAnswer(Guid id)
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

        var answer = await _unitOfWork.Answers.GetAnswerWithDetailsAsync(id);
        if (answer == null)
        {
            return NotFound(new { message = "Answer not found" });
        }

        var question = await _unitOfWork.Questions.GetByIdAsync(answer.QuestionId);
        if (question == null)
        {
            return NotFound(new { message = "Question not found" });
        }

        // Only the question author can accept an answer
        if (question.AuthorId != user.Id)
        {
            return Forbid();
        }

        // Unaccept all other answers for this question
        var allAnswers = await _unitOfWork.Answers.GetAnswersByQuestionAsync(answer.QuestionId);
        foreach (var a in allAnswers)
        {
            if (a.IsAccepted)
            {
                a.IsAccepted = false;
                await _unitOfWork.Answers.UpdateAsync(a);
            }
        }

        // Accept this answer
        answer.IsAccepted = true;
        await _unitOfWork.Answers.UpdateAsync(answer);
        await _unitOfWork.SaveChangesAsync();

        return Ok(answer.ToDto());
    }
}
