using StackOverflowClone.Core.Entities;

namespace StackOverflowClone.Core.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetUserWithQuestionsAndAnswersAsync(Guid id);
}
