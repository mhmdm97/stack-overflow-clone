using Microsoft.EntityFrameworkCore;
using StackOverflowClone.Core.Entities;
using StackOverflowClone.Core.Interfaces;
using StackOverflowClone.Infrastructure.Data;

namespace StackOverflowClone.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetUserWithQuestionsAndAnswersAsync(Guid id)
    {
        return await _dbSet
            .Include(u => u.Questions)
                .ThenInclude(q => q.QuestionTags)
                    .ThenInclude(qt => qt.Tag)
            .Include(u => u.Answers)
                .ThenInclude(a => a.Question)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
}
