namespace BelajarNET.Models.Entities;

public class StaticPage : BaseEntity
{
    public required string Slug { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
}
