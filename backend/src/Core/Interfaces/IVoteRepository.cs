using StackOverflowClone.Core.Entities;

namespace StackOverflowClone.Core.Interfaces;

public interface IVoteRepository : IRepository<Vote>
{
    Task<Vote?> GetVoteAsync(Guid userId, Guid targetId, VoteTargetType targetType);
    Task<int> GetVoteCountAsync(Guid targetId, VoteTargetType targetType);
}
