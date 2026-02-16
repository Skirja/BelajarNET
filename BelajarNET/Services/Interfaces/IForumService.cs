using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Elearning;

namespace BelajarNET.Services.Interfaces;

public interface IForumService
{
    Task<PagedResult<ForumThreadResponse>> GetThreadsAsync(
        int page,
        int pageSize,
        Guid? subjectId,
        Guid? classRoomId,
        string? search,
        CancellationToken ct);

    Task<ForumThreadDetailResponse?> GetThreadDetailAsync(Guid threadId, CancellationToken ct);

    Task<ForumThreadResponse> CreateThreadAsync(
        CreateForumThreadRequest request,
        Guid authorUserId,
        CancellationToken ct);

    Task<ForumThreadResponse> UpdateThreadAsync(
        Guid threadId,
        UpdateForumThreadRequest request,
        Guid userId,
        bool isAdmin,
        CancellationToken ct);

    Task DeleteThreadAsync(Guid threadId, Guid userId, bool isAdmin, CancellationToken ct);

    Task<ForumReplyResponse> CreateReplyAsync(
        Guid threadId,
        CreateForumReplyRequest request,
        Guid authorUserId,
        CancellationToken ct);

    Task<ForumReplyResponse> UpdateReplyAsync(
        Guid replyId,
        UpdateForumReplyRequest request,
        Guid userId,
        bool isAdmin,
        CancellationToken ct);

    Task DeleteReplyAsync(Guid replyId, Guid userId, bool isAdmin, CancellationToken ct);

    Task<ForumThreadResponse> TogglePinAsync(Guid threadId, CancellationToken ct);

    Task<ForumThreadResponse> ToggleLockAsync(Guid threadId, CancellationToken ct);
}
