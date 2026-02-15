using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Student;

namespace BelajarNET.Services.Interfaces;

public interface IParentStudentService
{
    Task<ApiResponse<object>> LinkParentToStudentAsync(LinkParentStudentRequest request, CancellationToken ct);
    Task<ApiResponse<object>> UnlinkParentFromStudentAsync(Guid parentUserId, Guid studentId, CancellationToken ct);
    Task<ApiResponse<List<StudentResponse>>> GetChildrenByParentIdAsync(Guid parentUserId, CancellationToken ct);
}
