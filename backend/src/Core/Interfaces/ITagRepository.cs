using StackOverflowClone.Core.Entities;

namespace StackOverflowClone.Core.Interfaces;

public interface ITagRepository : IRepository<Tag>
{
    Task<Tag?> GetByNameAsync(string name);
    Task<IEnumerable<Tag>> SearchTagsAsync(string searchTerm);
    Task<IEnumerable<Tag>> GetPopularTagsAsync(int count = 10);
}
