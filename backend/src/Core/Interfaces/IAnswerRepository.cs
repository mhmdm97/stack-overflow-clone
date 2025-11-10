using StackOverflowClone.Core.Entities;

namespace StackOverflowClone.Core.Interfaces;

public interface IAnswerRepository : IRepository<Answer>
{
    Task<IEnumerable<Answer>> GetAnswersByQuestionAsync(Guid questionId);
    Task<IEnumerable<Answer>> GetAnswersByUserAsync(Guid userId);
    Task<Answer?> GetAnswerWithDetailsAsync(Guid id);
}
