namespace BelajarNET.Models.DTOs.Common;

public record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data,
    List<string>? Errors = null
);
