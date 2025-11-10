using Microsoft.EntityFrameworkCore;
using StackOverflowClone.Core.Entities;
using StackOverflowClone.Core.Interfaces;
using StackOverflowClone.Infrastructure.Data;

namespace StackOverflowClone.Infrastructure.Repositories;

public class VoteRepository : Repository<Vote>, IVoteRepository
{
    public VoteRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Vote?> GetVoteAsync(Guid userId, Guid targetId, VoteTargetType targetType)
    {
        return await _dbSet
            .FirstOrDefaultAsync(v =>
                v.UserId == userId &&
                v.TargetId == targetId &&
                v.TargetType == targetType);
    }

    public async Task<int> GetVoteCountAsync(Guid targetId, VoteTargetType targetType)
    {
        return await _dbSet
            .Where(v => v.TargetId == targetId && v.TargetType == targetType)
            .SumAsync(v => (int)v.VoteType);
    }
}
