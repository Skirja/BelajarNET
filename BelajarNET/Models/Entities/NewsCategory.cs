namespace BelajarNET.Models.Entities;

public class NewsCategory : BaseEntity
{
    public required string Name { get; set; }
    public required string Slug { get; set; }

    // Navigation properties
    public ICollection<News> News { get; set; } = [];
}
