using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Elearning;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class QuestionBankService : IQuestionBankService
{
    private readonly AppDbContext _context;
    private readonly ILogger<QuestionBankService> _logger;
    private readonly FileStorageHelper _fileStorage;

    public QuestionBankService(AppDbContext context, ILogger<QuestionBankService> logger, FileStorageHelper fileStorage)
    {
        _context = context;
        _logger = logger;
        _fileStorage = fileStorage;
    }

    public async Task<PagedResult<QuestionBankResponse>> GetAllAsync(
        int page,
        int pageSize,
        Guid? subjectId,
        QuestionType? questionType,
        string? search,
        CancellationToken ct)
    {
        var query = _context.QuestionBankItems
            .Include(x => x.Subject)
            .Include(x => x.CreatedByTeacher)
            .AsQueryable();

        if (subjectId.HasValue)
            query = query.Where(x => x.SubjectId == subjectId.Value);

        if (questionType.HasValue)
            query = query.Where(x => x.QuestionType == questionType.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.QuestionText.Contains(search));

        query = query.OrderByDescending(x => x.CreatedAt);

        return await PaginationHelper.CreatePagedResultAsync(
            query,
            page,
            pageSize,
            entity => new QuestionBankResponse
            {
                Id = entity.Id,
                SubjectId = entity.SubjectId,
                SubjectName = entity.Subject.Name,
                CreatedByTeacherId = entity.CreatedByTeacherId,
                CreatedByTeacherName = entity.CreatedByTeacher.FullName,
                QuestionType = entity.QuestionType,
                QuestionText = entity.QuestionText,
                QuestionImagePath = entity.QuestionImagePath,
                OptionA = entity.OptionA,
                OptionB = entity.OptionB,
                OptionC = entity.OptionC,
                OptionD = entity.OptionD,
                OptionE = entity.OptionE,
                CorrectAnswer = entity.CorrectAnswer,
                Points = entity.Points,
                CreatedAt = entity.CreatedAt
            },
            ct);
    }

    public async Task<QuestionBankResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.QuestionBankItems
            .Include(x => x.Subject)
            .Include(x => x.CreatedByTeacher)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity == null)
            return null;

        return new QuestionBankResponse
        {
            Id = entity.Id,
            SubjectId = entity.SubjectId,
            SubjectName = entity.Subject.Name,
            CreatedByTeacherId = entity.CreatedByTeacherId,
            CreatedByTeacherName = entity.CreatedByTeacher.FullName,
            QuestionType = entity.QuestionType,
            QuestionText = entity.QuestionText,
            QuestionImagePath = entity.QuestionImagePath,
            OptionA = entity.OptionA,
            OptionB = entity.OptionB,
            OptionC = entity.OptionC,
            OptionD = entity.OptionD,
            OptionE = entity.OptionE,
            CorrectAnswer = entity.CorrectAnswer,
            Points = entity.Points,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<QuestionBankResponse> CreateAsync(
        CreateQuestionRequest request,
        IFormFile? image,
        Guid teacherId,
        CancellationToken ct)
    {
        var subject = await _context.Subjects.FindAsync([request.SubjectId], ct);
        if (subject == null)
            throw new NotFoundException("Mata pelajaran tidak ditemukan");

        var entity = new QuestionBankItem
        {
            SubjectId = request.SubjectId,
            CreatedByTeacherId = teacherId,
            QuestionType = request.QuestionType,
            QuestionText = request.QuestionText,
            OptionA = request.OptionA,
            OptionB = request.OptionB,
            OptionC = request.OptionC,
            OptionD = request.OptionD,
            OptionE = request.OptionE,
            CorrectAnswer = request.CorrectAnswer,
            Points = request.Points
        };

        if (image != null)
        {
            var relativePath = await _fileStorage.SaveFileAsync(
                image,
                "exam-images",
                ct);

            entity.QuestionImagePath = relativePath;
        }

        _context.QuestionBankItems.Add(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Question bank item created by teacher {TeacherId}", teacherId);

        return new QuestionBankResponse
        {
            Id = entity.Id,
            SubjectId = entity.SubjectId,
            SubjectName = subject.Name,
            CreatedByTeacherId = entity.CreatedByTeacherId,
            CreatedByTeacherName = string.Empty,
            QuestionType = entity.QuestionType,
            QuestionText = entity.QuestionText,
            QuestionImagePath = entity.QuestionImagePath,
            OptionA = entity.OptionA,
            OptionB = entity.OptionB,
            OptionC = entity.OptionC,
            OptionD = entity.OptionD,
            OptionE = entity.OptionE,
            CorrectAnswer = entity.CorrectAnswer,
            Points = entity.Points,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<QuestionBankResponse> UpdateAsync(
        Guid id,
        UpdateQuestionRequest request,
        IFormFile? image,
        CancellationToken ct)
    {
        var entity = await _context.QuestionBankItems
            .Include(x => x.Subject)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity == null)
            throw new NotFoundException("Soal tidak ditemukan");

        entity.QuestionType = request.QuestionType;
        entity.QuestionText = request.QuestionText;
        entity.OptionA = request.OptionA;
        entity.OptionB = request.OptionB;
        entity.OptionC = request.OptionC;
        entity.OptionD = request.OptionD;
        entity.OptionE = request.OptionE;
        entity.CorrectAnswer = request.CorrectAnswer;
        entity.Points = request.Points;

        if (image != null)
        {
            if (!string.IsNullOrEmpty(entity.QuestionImagePath))
            {
                _fileStorage.DeleteFile(entity.QuestionImagePath);
            }

            var relativePath = await _fileStorage.SaveFileAsync(
                image,
                "exam-images",
                ct);

            entity.QuestionImagePath = relativePath;
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Question bank item {Id} updated", id);

        return new QuestionBankResponse
        {
            Id = entity.Id,
            SubjectId = entity.SubjectId,
            SubjectName = entity.Subject.Name,
            CreatedByTeacherId = entity.CreatedByTeacherId,
            CreatedByTeacherName = string.Empty,
            QuestionType = entity.QuestionType,
            QuestionText = entity.QuestionText,
            QuestionImagePath = entity.QuestionImagePath,
            OptionA = entity.OptionA,
            OptionB = entity.OptionB,
            OptionC = entity.OptionC,
            OptionD = entity.OptionD,
            OptionE = entity.OptionE,
            CorrectAnswer = entity.CorrectAnswer,
            Points = entity.Points,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.QuestionBankItems.FindAsync([id], ct);
        if (entity == null)
            throw new NotFoundException("Soal tidak ditemukan");

        var isUsedInExam = await _context.ExamQuestions
            .AnyAsync(x => x.QuestionBankItemId == id, ct);

        if (isUsedInExam)
            throw new ConflictException("Soal tidak bisa dihapus karena sudah digunakan dalam ujian");

        if (!string.IsNullOrEmpty(entity.QuestionImagePath))
        {
            _fileStorage.DeleteFile(entity.QuestionImagePath);
        }

        _context.QuestionBankItems.Remove(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Question bank item {Id} deleted", id);
    }
}
