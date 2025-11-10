using Microsoft.EntityFrameworkCore;
using StackOverflowClone.Core.Entities;
using StackOverflowClone.Core.Interfaces;
using StackOverflowClone.Infrastructure.Data;

namespace StackOverflowClone.Infrastructure.Repositories;

public class TagRepository : Repository<Tag>, ITagRepository
{
    public TagRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Tag?> GetByNameAsync(string name)
    {
        return await _dbSet
            .FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower());
    }

    public async Task<IEnumerable<Tag>> SearchTagsAsync(string searchTerm)
    {
        return await _dbSet
            .Where(t => t.Name.Contains(searchTerm))
            .OrderByDescending(t => t.Count)
            .Take(10)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tag>> GetPopularTagsAsync(int count = 10)
    {
        return await _dbSet
            .OrderByDescending(t => t.Count)
            .Take(count)
            .ToListAsync();
    }
}
