using Microsoft.EntityFrameworkCore;
using StackOverflowClone.Core.Entities;
using StackOverflowClone.Core.Interfaces;
using StackOverflowClone.Infrastructure.Data;

namespace StackOverflowClone.Infrastructure.Repositories;

public class AnswerRepository : Repository<Answer>, IAnswerRepository
{
    public AnswerRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Answer>> GetAnswersByQuestionAsync(Guid questionId)
    {
        return await _dbSet
            .Include(a => a.Author)
            .Where(a => a.QuestionId == questionId)
            .OrderByDescending(a => a.IsAccepted)
            .ThenByDescending(a => a.Votes)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Answer>> GetAnswersByUserAsync(Guid userId)
    {
        return await _dbSet
            .Include(a => a.Author)
            .Include(a => a.Question)
            .Where(a => a.AuthorId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<Answer?> GetAnswerWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(a => a.Author)
            .Include(a => a.Question)
                .ThenInclude(q => q.Author)
            .FirstOrDefaultAsync(a => a.Id == id);
    }
}
