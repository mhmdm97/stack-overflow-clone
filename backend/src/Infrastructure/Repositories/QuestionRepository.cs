using Microsoft.EntityFrameworkCore;
using StackOverflowClone.Core.Entities;
using StackOverflowClone.Core.Interfaces;
using StackOverflowClone.Infrastructure.Data;

namespace StackOverflowClone.Infrastructure.Repositories;

public class QuestionRepository : Repository<Question>, IQuestionRepository
{
    public QuestionRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<(IEnumerable<Question> Questions, int TotalCount)> GetQuestionsAsync(
        int page,
        int pageSize,
        string? sortBy = null,
        string? searchTerm = null,
        List<string>? tags = null)
    {
        var query = _dbSet
            .Include(q => q.Author)
            .Include(q => q.QuestionTags)
                .ThenInclude(qt => qt.Tag)
            .Include(q => q.Answers)
            .AsQueryable();

        // Filter by search term
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(q =>
                q.Title.Contains(searchTerm) ||
                q.Body.Contains(searchTerm));
        }

        // Filter by tags
        if (tags != null && tags.Any())
        {
            query = query.Where(q =>
                q.QuestionTags.Any(qt => tags.Contains(qt.Tag.Name)));
        }

        // Sort
        query = sortBy?.ToLower() switch
        {
            "votes" => query.OrderByDescending(q => q.Votes),
            "views" => query.OrderByDescending(q => q.ViewCount),
            "oldest" => query.OrderBy(q => q.CreatedAt),
            _ => query.OrderByDescending(q => q.CreatedAt) // Default: newest
        };

        var totalCount = await query.CountAsync();
        var questions = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (questions, totalCount);
    }

    public async Task<Question?> GetQuestionWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(q => q.Author)
            .Include(q => q.QuestionTags)
                .ThenInclude(qt => qt.Tag)
            .Include(q => q.Answers)
                .ThenInclude(a => a.Author)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<IEnumerable<Question>> GetQuestionsByUserAsync(Guid userId)
    {
        return await _dbSet
            .Include(q => q.Author)
            .Include(q => q.QuestionTags)
                .ThenInclude(qt => qt.Tag)
            .Include(q => q.Answers)
            .Where(q => q.AuthorId == userId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Question>> SearchQuestionsAsync(string searchTerm, List<string>? tags = null)
    {
        var query = _dbSet
            .Include(q => q.Author)
            .Include(q => q.QuestionTags)
                .ThenInclude(qt => qt.Tag)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(q =>
                q.Title.Contains(searchTerm) ||
                q.Body.Contains(searchTerm));
        }

        if (tags != null && tags.Any())
        {
            query = query.Where(q =>
                q.QuestionTags.Any(qt => tags.Contains(qt.Tag.Name)));
        }

        return await query
            .OrderByDescending(q => q.CreatedAt)
            .Take(50)
            .ToListAsync();
    }

    public async Task IncrementViewCountAsync(Guid id)
    {
        var question = await _dbSet.FindAsync(id);
        if (question != null)
        {
            question.ViewCount++;
            _dbSet.Update(question);
        }
    }
}
