namespace BelajarNET.Models.Entities;

public class Slider : BaseEntity
{
    public required string Title { get; set; }
    public string? Subtitle { get; set; }
    public required string ImagePath { get; set; }
    public string? LinkUrl { get; set; }
    public int OrderIndex { get; set; }
    public bool IsActive { get; set; }
}
