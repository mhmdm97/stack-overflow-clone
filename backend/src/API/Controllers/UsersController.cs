using Microsoft.AspNetCore.Mvc;
using StackOverflowClone.API.Helpers;
using StackOverflowClone.Application.DTOs;
using StackOverflowClone.Core.Interfaces;

namespace StackOverflowClone.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public UsersController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/users/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<UserProfileDto>> GetUser(Guid id)
    {
        var user = await _unitOfWork.Users.GetUserWithQuestionsAndAnswersAsync(id);

        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        var profile = new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Reputation = user.Reputation,
            CreatedAt = user.CreatedAt,
            QuestionCount = user.Questions?.Count ?? 0,
            AnswerCount = user.Answers?.Count ?? 0,
            RecentQuestions = user.Questions?
                .OrderByDescending(q => q.CreatedAt)
                .Take(5)
                .Select(q => q.ToSummaryDto())
                .ToList() ?? new List<QuestionSummaryDto>(),
            RecentAnswers = user.Answers?
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .Select(a => a.ToSummaryDto())
                .ToList() ?? new List<AnswerSummaryDto>()
        };

        return Ok(profile);
    }

    // GET: api/users/{id}/questions
    [HttpGet("{id}/questions")]
    public async Task<ActionResult<IEnumerable<QuestionSummaryDto>>> GetUserQuestions(Guid id)
    {
        var questions = await _unitOfWork.Questions.GetQuestionsByUserAsync(id);
        return Ok(questions.Select(q => q.ToSummaryDto()));
    }

    // GET: api/users/{id}/answers
    [HttpGet("{id}/answers")]
    public async Task<ActionResult<IEnumerable<AnswerSummaryDto>>> GetUserAnswers(Guid id)
    {
        var answers = await _unitOfWork.Answers.GetAnswersByUserAsync(id);
        return Ok(answers.Select(a => a.ToSummaryDto()));
    }
}
