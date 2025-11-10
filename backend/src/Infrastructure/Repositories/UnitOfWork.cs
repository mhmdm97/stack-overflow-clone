using Microsoft.EntityFrameworkCore.Storage;
using StackOverflowClone.Core.Interfaces;
using StackOverflowClone.Infrastructure.Data;

namespace StackOverflowClone.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public IQuestionRepository Questions { get; }
    public IAnswerRepository Answers { get; }
    public IUserRepository Users { get; }
    public ITagRepository Tags { get; }
    public IVoteRepository Votes { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Questions = new QuestionRepository(_context);
        Answers = new AnswerRepository(_context);
        Users = new UserRepository(_context);
        Tags = new TagRepository(_context);
        Votes = new VoteRepository(_context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
