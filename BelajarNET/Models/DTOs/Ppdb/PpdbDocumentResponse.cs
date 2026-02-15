namespace BelajarNET.Models.DTOs.Ppdb;

public record PpdbDocumentResponse
{
    public Guid Id { get; init; }
    public string DocumentType { get; init; } = string.Empty;
    public string FilePath { get; init; } = string.Empty;
    public string FileName { get; init; } = string.Empty;
}
