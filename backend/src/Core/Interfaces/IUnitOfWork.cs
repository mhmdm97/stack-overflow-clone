namespace StackOverflowClone.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IQuestionRepository Questions { get; }
    IAnswerRepository Answers { get; }
    IUserRepository Users { get; }
    ITagRepository Tags { get; }
    IVoteRepository Votes { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
