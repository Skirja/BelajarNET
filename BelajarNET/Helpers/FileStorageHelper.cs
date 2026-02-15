namespace BelajarNET.Helpers;

public class FileStorageHelper
{
    private readonly string _baseUploadPath;
    private readonly ILogger<FileStorageHelper> _logger;

    public FileStorageHelper(IWebHostEnvironment env, ILogger<FileStorageHelper> logger)
    {
        _baseUploadPath = Path.Combine(env.WebRootPath, "uploads");
        _logger = logger;

        if (!Directory.Exists(_baseUploadPath))
        {
            Directory.CreateDirectory(_baseUploadPath);
        }
    }

    public async Task<string> SaveFileAsync(IFormFile file, string subFolder, CancellationToken ct)
    {
        if (file.Length == 0)
            throw new ArgumentException("File is empty", nameof(file));

        var folderPath = Path.Combine(_baseUploadPath, subFolder);
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        var filePath = Path.Combine(folderPath, uniqueFileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream, ct);

        _logger.LogInformation("File saved: {FilePath}", filePath);

        return Path.Combine(subFolder, uniqueFileName);
    }

    public void DeleteFile(string relativePath)
    {
        var fullPath = Path.Combine(_baseUploadPath, relativePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("File deleted: {FilePath}", fullPath);
        }
    }

    public bool FileExists(string relativePath)
    {
        var fullPath = Path.Combine(_baseUploadPath, relativePath);
        return File.Exists(fullPath);
    }
}
