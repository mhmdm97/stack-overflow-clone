namespace StackOverflowClone.Core.Entities;

public class Tag
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; } = 0;

    // Navigation properties
    public ICollection<QuestionTag> QuestionTags { get; set; } = new List<QuestionTag>();
}
