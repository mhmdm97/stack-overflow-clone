using StackOverflowClone.Core.Entities;

namespace StackOverflowClone.Core.Interfaces;

public interface IQuestionRepository : IRepository<Question>
{
    Task<(IEnumerable<Question> Questions, int TotalCount)> GetQuestionsAsync(
        int page,
        int pageSize,
        string? sortBy = null,
        string? searchTerm = null,
        List<string>? tags = null);

    Task<Question?> GetQuestionWithDetailsAsync(Guid id);
    Task<IEnumerable<Question>> GetQuestionsByUserAsync(Guid userId);
    Task<IEnumerable<Question>> SearchQuestionsAsync(string searchTerm, List<string>? tags = null);
    Task IncrementViewCountAsync(Guid id);
}
