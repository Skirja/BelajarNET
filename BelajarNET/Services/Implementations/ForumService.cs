using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Elearning;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class ForumService : IForumService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ForumService> _logger;

    public ForumService(AppDbContext context, ILogger<ForumService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<ForumThreadResponse>> GetThreadsAsync(
        int page,
        int pageSize,
        Guid? subjectId,
        Guid? classRoomId,
        string? search,
        CancellationToken ct)
    {
        var query = _context.ForumThreads
            .Include(x => x.Subject)
            .Include(x => x.ClassRoom)
            .Include(x => x.AuthorUser)
            .Include(x => x.Replies)
            .AsQueryable();

        if (subjectId.HasValue)
            query = query.Where(x => x.SubjectId == subjectId.Value);

        if (classRoomId.HasValue)
            query = query.Where(x => x.ClassRoomId == classRoomId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Title.Contains(search) || x.Content.Contains(search));

        query = query.OrderByDescending(x => x.IsPinned)
            .ThenByDescending(x => x.CreatedAt);

        return await PaginationHelper.CreatePagedResultAsync(
            query,
            page,
            pageSize,
            entity => new ForumThreadResponse
            {
                Id = entity.Id,
                SubjectId = entity.SubjectId,
                SubjectName = entity.Subject.Name,
                ClassRoomId = entity.ClassRoomId,
                ClassRoomName = entity.ClassRoom.Name,
                Title = entity.Title,
                Content = entity.Content,
                AuthorUserId = entity.AuthorUserId,
                AuthorName = entity.AuthorUser.FullName,
                IsPinned = entity.IsPinned,
                IsLocked = entity.IsLocked,
                ReplyCount = entity.Replies.Count,
                CreatedAt = entity.CreatedAt
            },
            ct);
    }

    public async Task<ForumThreadDetailResponse?> GetThreadDetailAsync(Guid threadId, CancellationToken ct)
    {
        var thread = await _context.ForumThreads
            .Include(x => x.Subject)
            .Include(x => x.ClassRoom)
            .Include(x => x.AuthorUser)
            .Include(x => x.Replies)
                .ThenInclude(x => x.AuthorUser)
            .FirstOrDefaultAsync(x => x.Id == threadId, ct);

        if (thread == null)
            return null;

        return new ForumThreadDetailResponse
        {
            Id = thread.Id,
            SubjectId = thread.SubjectId,
            SubjectName = thread.Subject.Name,
            ClassRoomId = thread.ClassRoomId,
            ClassRoomName = thread.ClassRoom.Name,
            Title = thread.Title,
            Content = thread.Content,
            AuthorUserId = thread.AuthorUserId,
            AuthorName = thread.AuthorUser.FullName,
            IsPinned = thread.IsPinned,
            IsLocked = thread.IsLocked,
            CreatedAt = thread.CreatedAt,
            Replies = thread.Replies.OrderBy(x => x.CreatedAt).Select(r => new ForumReplyResponse
            {
                Id = r.Id,
                Content = r.Content,
                AuthorUserId = r.AuthorUserId,
                AuthorName = r.AuthorUser.FullName,
                CreatedAt = r.CreatedAt
            }).ToList()
        };
    }

    public async Task<ForumThreadResponse> CreateThreadAsync(
        CreateForumThreadRequest request,
        Guid authorUserId,
        CancellationToken ct)
    {
        var subject = await _context.Subjects.FindAsync([request.SubjectId], ct);
        if (subject == null)
            throw new NotFoundException("Mata pelajaran tidak ditemukan");

        var classRoom = await _context.ClassRooms.FindAsync([request.ClassRoomId], ct);
        if (classRoom == null)
            throw new NotFoundException("Kelas tidak ditemukan");

        var semester = await _context.Semesters.FindAsync([request.SemesterId], ct);
        if (semester == null)
            throw new NotFoundException("Semester tidak ditemukan");

        var thread = new ForumThread
        {
            SubjectId = request.SubjectId,
            ClassRoomId = request.ClassRoomId,
            SemesterId = request.SemesterId,
            Title = request.Title,
            Content = request.Content,
            AuthorUserId = authorUserId,
            IsPinned = false,
            IsLocked = false
        };

        _context.ForumThreads.Add(thread);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Forum thread {Title} created by user {UserId}", thread.Title, authorUserId);

        return new ForumThreadResponse
        {
            Id = thread.Id,
            SubjectId = thread.SubjectId,
            SubjectName = subject.Name,
            ClassRoomId = thread.ClassRoomId,
            ClassRoomName = classRoom.Name,
            Title = thread.Title,
            Content = thread.Content,
            AuthorUserId = thread.AuthorUserId,
            AuthorName = string.Empty,
            IsPinned = thread.IsPinned,
            IsLocked = thread.IsLocked,
            ReplyCount = 0,
            CreatedAt = thread.CreatedAt
        };
    }

    public async Task<ForumThreadResponse> UpdateThreadAsync(
        Guid threadId,
        UpdateForumThreadRequest request,
        Guid userId,
        bool isAdmin,
        CancellationToken ct)
    {
        var thread = await _context.ForumThreads
            .Include(x => x.Subject)
            .Include(x => x.ClassRoom)
            .Include(x => x.Replies)
            .FirstOrDefaultAsync(x => x.Id == threadId, ct);

        if (thread == null)
            throw new NotFoundException("Thread tidak ditemukan");

        if (!isAdmin && thread.AuthorUserId != userId)
            throw new ForbiddenException("Anda tidak memiliki akses untuk mengubah thread ini");

        thread.Title = request.Title;
        thread.Content = request.Content;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Forum thread {Id} updated by user {UserId}", threadId, userId);

        return new ForumThreadResponse
        {
            Id = thread.Id,
            SubjectId = thread.SubjectId,
            SubjectName = thread.Subject.Name,
            ClassRoomId = thread.ClassRoomId,
            ClassRoomName = thread.ClassRoom.Name,
            Title = thread.Title,
            Content = thread.Content,
            AuthorUserId = thread.AuthorUserId,
            AuthorName = string.Empty,
            IsPinned = thread.IsPinned,
            IsLocked = thread.IsLocked,
            ReplyCount = thread.Replies.Count,
            CreatedAt = thread.CreatedAt
        };
    }

    public async Task DeleteThreadAsync(Guid threadId, Guid userId, bool isAdmin, CancellationToken ct)
    {
        var thread = await _context.ForumThreads.FindAsync([threadId], ct);
        if (thread == null)
            throw new NotFoundException("Thread tidak ditemukan");

        if (!isAdmin && thread.AuthorUserId != userId)
            throw new ForbiddenException("Anda tidak memiliki akses untuk menghapus thread ini");

        _context.ForumThreads.Remove(thread);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Forum thread {Id} deleted by user {UserId}", threadId, userId);
    }

    public async Task<ForumReplyResponse> CreateReplyAsync(
        Guid threadId,
        CreateForumReplyRequest request,
        Guid authorUserId,
        CancellationToken ct)
    {
        var thread = await _context.ForumThreads.FindAsync([threadId], ct);
        if (thread == null)
            throw new NotFoundException("Thread tidak ditemukan");

        if (thread.IsLocked)
            throw new ConflictException("Thread sudah dikunci, tidak bisa menambahkan balasan");

        var reply = new ForumReply
        {
            ForumThreadId = threadId,
            Content = request.Content,
            AuthorUserId = authorUserId
        };

        _context.ForumReplies.Add(reply);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Reply added to thread {ThreadId} by user {UserId}", threadId, authorUserId);

        return new ForumReplyResponse
        {
            Id = reply.Id,
            Content = reply.Content,
            AuthorUserId = reply.AuthorUserId,
            AuthorName = string.Empty,
            CreatedAt = reply.CreatedAt
        };
    }

    public async Task<ForumReplyResponse> UpdateReplyAsync(
        Guid replyId,
        UpdateForumReplyRequest request,
        Guid userId,
        bool isAdmin,
        CancellationToken ct)
    {
        var reply = await _context.ForumReplies
            .FirstOrDefaultAsync(x => x.Id == replyId, ct);

        if (reply == null)
            throw new NotFoundException("Balasan tidak ditemukan");

        if (!isAdmin && reply.AuthorUserId != userId)
            throw new ForbiddenException("Anda tidak memiliki akses untuk mengubah balasan ini");

        reply.Content = request.Content;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Reply {Id} updated by user {UserId}", replyId, userId);

        return new ForumReplyResponse
        {
            Id = reply.Id,
            Content = reply.Content,
            AuthorUserId = reply.AuthorUserId,
            AuthorName = string.Empty,
            CreatedAt = reply.CreatedAt
        };
    }

    public async Task DeleteReplyAsync(Guid replyId, Guid userId, bool isAdmin, CancellationToken ct)
    {
        var reply = await _context.ForumReplies.FindAsync([replyId], ct);
        if (reply == null)
            throw new NotFoundException("Balasan tidak ditemukan");

        if (!isAdmin && reply.AuthorUserId != userId)
            throw new ForbiddenException("Anda tidak memiliki akses untuk menghapus balasan ini");

        _context.ForumReplies.Remove(reply);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Reply {Id} deleted by user {UserId}", replyId, userId);
    }

    public async Task<ForumThreadResponse> TogglePinAsync(Guid threadId, CancellationToken ct)
    {
        var thread = await _context.ForumThreads
            .Include(x => x.Subject)
            .Include(x => x.ClassRoom)
            .Include(x => x.Replies)
            .FirstOrDefaultAsync(x => x.Id == threadId, ct);

        if (thread == null)
            throw new NotFoundException("Thread tidak ditemukan");

        thread.IsPinned = !thread.IsPinned;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Forum thread {Id} pin status changed to {IsPinned}", threadId, thread.IsPinned);

        return new ForumThreadResponse
        {
            Id = thread.Id,
            SubjectId = thread.SubjectId,
            SubjectName = thread.Subject.Name,
            ClassRoomId = thread.ClassRoomId,
            ClassRoomName = thread.ClassRoom.Name,
            Title = thread.Title,
            Content = thread.Content,
            AuthorUserId = thread.AuthorUserId,
            AuthorName = string.Empty,
            IsPinned = thread.IsPinned,
            IsLocked = thread.IsLocked,
            ReplyCount = thread.Replies.Count,
            CreatedAt = thread.CreatedAt
        };
    }

    public async Task<ForumThreadResponse> ToggleLockAsync(Guid threadId, CancellationToken ct)
    {
        var thread = await _context.ForumThreads
            .Include(x => x.Subject)
            .Include(x => x.ClassRoom)
            .Include(x => x.Replies)
            .FirstOrDefaultAsync(x => x.Id == threadId, ct);

        if (thread == null)
            throw new NotFoundException("Thread tidak ditemukan");

        thread.IsLocked = !thread.IsLocked;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Forum thread {Id} lock status changed to {IsLocked}", threadId, thread.IsLocked);

        return new ForumThreadResponse
        {
            Id = thread.Id,
            SubjectId = thread.SubjectId,
            SubjectName = thread.Subject.Name,
            ClassRoomId = thread.ClassRoomId,
            ClassRoomName = thread.ClassRoom.Name,
            Title = thread.Title,
            Content = thread.Content,
            AuthorUserId = thread.AuthorUserId,
            AuthorName = string.Empty,
            IsPinned = thread.IsPinned,
            IsLocked = thread.IsLocked,
            ReplyCount = thread.Replies.Count,
            CreatedAt = thread.CreatedAt
        };
    }
}
