using Microsoft.AspNetCore.Mvc;
using StackOverflowClone.API.Helpers;
using StackOverflowClone.Application.DTOs;
using StackOverflowClone.Core.Interfaces;

namespace StackOverflowClone.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public TagsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/tags
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TagDto>>> GetTags([FromQuery] int count = 50)
    {
        var tags = await _unitOfWork.Tags.GetPopularTagsAsync(count);
        return Ok(tags.Select(t => t.ToDto()));
    }

    // GET: api/tags/search?q=keyword
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<TagDto>>> SearchTags([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return BadRequest(new { message = "Search term is required" });
        }

        var tags = await _unitOfWork.Tags.SearchTagsAsync(q);
        return Ok(tags.Select(t => t.ToDto()));
    }
}
