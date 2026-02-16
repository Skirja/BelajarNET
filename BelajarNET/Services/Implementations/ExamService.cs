using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Elearning;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class ExamService : IExamService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ExamService> _logger;

    public ExamService(AppDbContext context, ILogger<ExamService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<ExamResponse>> GetAllAsync(
        int page,
        int pageSize,
        Guid? teacherId,
        Guid? classRoomId,
        Guid? subjectId,
        bool? isActive,
        CancellationToken ct)
    {
        var query = _context.Exams
            .Include(x => x.Subject)
            .Include(x => x.Teacher)
            .Include(x => x.ClassRoom)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .Include(x => x.ExamQuestions)
                .ThenInclude(x => x.QuestionBankItem)
            .AsQueryable();

        if (teacherId.HasValue)
            query = query.Where(x => x.TeacherId == teacherId.Value);

        if (classRoomId.HasValue)
            query = query.Where(x => x.ClassRoomId == classRoomId.Value);

        if (subjectId.HasValue)
            query = query.Where(x => x.SubjectId == subjectId.Value);

        if (isActive.HasValue)
            query = query.Where(x => x.IsActive == isActive.Value);

        query = query.OrderByDescending(x => x.CreatedAt);

        return await PaginationHelper.CreatePagedResultAsync(
            query,
            page,
            pageSize,
            entity => new ExamResponse
            {
                Id = entity.Id,
                SubjectId = entity.SubjectId,
                SubjectName = entity.Subject.Name,
                TeacherId = entity.TeacherId,
                TeacherName = entity.Teacher.FullName,
                ClassRoomId = entity.ClassRoomId,
                ClassRoomName = entity.ClassRoom.Name,
                SemesterId = entity.SemesterId,
                SemesterName = $"{entity.Semester.Type} - {entity.Semester.AcademicYear.Name}",
                Title = entity.Title,
                ExamType = entity.ExamType,
                DurationMinutes = entity.DurationMinutes,
                StartTime = entity.StartTime,
                EndTime = entity.EndTime,
                ShuffleQuestions = entity.ShuffleQuestions,
                ShuffleOptions = entity.ShuffleOptions,
                IsActive = entity.IsActive,
                TotalQuestions = entity.ExamQuestions.Count,
                TotalPoints = entity.ExamQuestions.Sum(x => x.QuestionBankItem.Points),
                CreatedAt = entity.CreatedAt
            },
            ct);
    }

    public async Task<ExamResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Exams
            .Include(x => x.Subject)
            .Include(x => x.Teacher)
            .Include(x => x.ClassRoom)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .Include(x => x.ExamQuestions)
                .ThenInclude(x => x.QuestionBankItem)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity == null)
            return null;

        return new ExamResponse
        {
            Id = entity.Id,
            SubjectId = entity.SubjectId,
            SubjectName = entity.Subject.Name,
            TeacherId = entity.TeacherId,
            TeacherName = entity.Teacher.FullName,
            ClassRoomId = entity.ClassRoomId,
            ClassRoomName = entity.ClassRoom.Name,
            SemesterId = entity.SemesterId,
            SemesterName = $"{entity.Semester.Type} - {entity.Semester.AcademicYear.Name}",
            Title = entity.Title,
            ExamType = entity.ExamType,
            DurationMinutes = entity.DurationMinutes,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            ShuffleQuestions = entity.ShuffleQuestions,
            ShuffleOptions = entity.ShuffleOptions,
            IsActive = entity.IsActive,
            TotalQuestions = entity.ExamQuestions.Count,
            TotalPoints = entity.ExamQuestions.Sum(x => x.QuestionBankItem.Points),
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<ExamDetailResponse?> GetDetailAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Exams
            .Include(x => x.Subject)
            .Include(x => x.Teacher)
            .Include(x => x.ClassRoom)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .Include(x => x.ExamQuestions)
                .ThenInclude(x => x.QuestionBankItem)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity == null)
            return null;

        return new ExamDetailResponse
        {
            Id = entity.Id,
            SubjectId = entity.SubjectId,
            SubjectName = entity.Subject.Name,
            TeacherId = entity.TeacherId,
            TeacherName = entity.Teacher.FullName,
            ClassRoomId = entity.ClassRoomId,
            ClassRoomName = entity.ClassRoom.Name,
            SemesterId = entity.SemesterId,
            SemesterName = $"{entity.Semester.Type} - {entity.Semester.AcademicYear.Name}",
            Title = entity.Title,
            ExamType = entity.ExamType,
            DurationMinutes = entity.DurationMinutes,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            ShuffleQuestions = entity.ShuffleQuestions,
            ShuffleOptions = entity.ShuffleOptions,
            IsActive = entity.IsActive,
            Questions = entity.ExamQuestions.OrderBy(x => x.OrderIndex).Select(eq => new ExamQuestionItem
            {
                ExamQuestionId = eq.Id,
                QuestionBankItemId = eq.QuestionBankItemId,
                OrderIndex = eq.OrderIndex,
                QuestionType = eq.QuestionBankItem.QuestionType,
                QuestionText = eq.QuestionBankItem.QuestionText,
                QuestionImagePath = eq.QuestionBankItem.QuestionImagePath,
                OptionA = eq.QuestionBankItem.OptionA,
                OptionB = eq.QuestionBankItem.OptionB,
                OptionC = eq.QuestionBankItem.OptionC,
                OptionD = eq.QuestionBankItem.OptionD,
                OptionE = eq.QuestionBankItem.OptionE,
                CorrectAnswer = eq.QuestionBankItem.CorrectAnswer,
                Points = eq.QuestionBankItem.Points
            }).ToList(),
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<ExamResponse> CreateAsync(CreateExamRequest request, Guid teacherId, CancellationToken ct)
    {
        var subject = await _context.Subjects.FindAsync([request.SubjectId], ct);
        if (subject == null)
            throw new NotFoundException("Mata pelajaran tidak ditemukan");

        var classRoom = await _context.ClassRooms.FindAsync([request.ClassRoomId], ct);
        if (classRoom == null)
            throw new NotFoundException("Kelas tidak ditemukan");

        var semester = await _context.Semesters
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == request.SemesterId, ct);
        if (semester == null)
            throw new NotFoundException("Semester tidak ditemukan");

        var questions = await _context.QuestionBankItems
            .Where(x => request.QuestionIds.Contains(x.Id))
            .ToListAsync(ct);

        if (questions.Count != request.QuestionIds.Count)
            throw new NotFoundException("Beberapa soal tidak ditemukan");

        if (questions.Any(x => x.SubjectId != request.SubjectId))
            throw new BadRequestException("Semua soal harus dari mata pelajaran yang sama");

        var exam = new Exam
        {
            SubjectId = request.SubjectId,
            TeacherId = teacherId,
            ClassRoomId = request.ClassRoomId,
            SemesterId = request.SemesterId,
            Title = request.Title,
            ExamType = request.ExamType,
            DurationMinutes = request.DurationMinutes,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            ShuffleQuestions = request.ShuffleQuestions,
            ShuffleOptions = request.ShuffleOptions,
            IsActive = false
        };

        _context.Exams.Add(exam);
        await _context.SaveChangesAsync(ct);

        for (int i = 0; i < request.QuestionIds.Count; i++)
        {
            var examQuestion = new ExamQuestion
            {
                ExamId = exam.Id,
                QuestionBankItemId = request.QuestionIds[i],
                OrderIndex = i + 1
            };
            _context.ExamQuestions.Add(examQuestion);
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Exam {Title} created by teacher {TeacherId} with {Count} questions",
            exam.Title, teacherId, request.QuestionIds.Count);

        return new ExamResponse
        {
            Id = exam.Id,
            SubjectId = exam.SubjectId,
            SubjectName = subject.Name,
            TeacherId = exam.TeacherId,
            TeacherName = string.Empty,
            ClassRoomId = exam.ClassRoomId,
            ClassRoomName = classRoom.Name,
            SemesterId = exam.SemesterId,
            SemesterName = $"{semester.Type} - {semester.AcademicYear.Name}",
            Title = exam.Title,
            ExamType = exam.ExamType,
            DurationMinutes = exam.DurationMinutes,
            StartTime = exam.StartTime,
            EndTime = exam.EndTime,
            ShuffleQuestions = exam.ShuffleQuestions,
            ShuffleOptions = exam.ShuffleOptions,
            IsActive = exam.IsActive,
            TotalQuestions = request.QuestionIds.Count,
            TotalPoints = questions.Sum(x => x.Points),
            CreatedAt = exam.CreatedAt
        };
    }

    public async Task<ExamResponse> UpdateAsync(Guid id, UpdateExamRequest request, Guid teacherId, CancellationToken ct)
    {
        var exam = await _context.Exams
            .Include(x => x.Subject)
            .Include(x => x.ClassRoom)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .Include(x => x.ExamQuestions)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (exam == null)
            throw new NotFoundException("Ujian tidak ditemukan");

        if (exam.TeacherId != teacherId)
            throw new ForbiddenException("Anda tidak memiliki akses untuk mengubah ujian ini");

        var hasSubmissions = await _context.ExamSessions
            .AnyAsync(x => x.ExamId == id && x.SubmittedAt != null, ct);

        if (hasSubmissions)
            throw new ConflictException("Tidak bisa mengubah ujian yang sudah ada pengumpulan");

        exam.Title = request.Title;
        exam.ExamType = request.ExamType;
        exam.DurationMinutes = request.DurationMinutes;
        exam.StartTime = request.StartTime;
        exam.EndTime = request.EndTime;
        exam.ShuffleQuestions = request.ShuffleQuestions;
        exam.ShuffleOptions = request.ShuffleOptions;

        _context.ExamQuestions.RemoveRange(exam.ExamQuestions);

        var questions = await _context.QuestionBankItems
            .Where(x => request.QuestionIds.Contains(x.Id))
            .ToListAsync(ct);

        if (questions.Count != request.QuestionIds.Count)
            throw new NotFoundException("Beberapa soal tidak ditemukan");

        for (int i = 0; i < request.QuestionIds.Count; i++)
        {
            var examQuestion = new ExamQuestion
            {
                ExamId = exam.Id,
                QuestionBankItemId = request.QuestionIds[i],
                OrderIndex = i + 1
            };
            _context.ExamQuestions.Add(examQuestion);
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Exam {Id} updated by teacher {TeacherId}", id, teacherId);

        return new ExamResponse
        {
            Id = exam.Id,
            SubjectId = exam.SubjectId,
            SubjectName = exam.Subject.Name,
            TeacherId = exam.TeacherId,
            TeacherName = string.Empty,
            ClassRoomId = exam.ClassRoomId,
            ClassRoomName = exam.ClassRoom.Name,
            SemesterId = exam.SemesterId,
            SemesterName = $"{exam.Semester.Type} - {exam.Semester.AcademicYear.Name}",
            Title = exam.Title,
            ExamType = exam.ExamType,
            DurationMinutes = exam.DurationMinutes,
            StartTime = exam.StartTime,
            EndTime = exam.EndTime,
            ShuffleQuestions = exam.ShuffleQuestions,
            ShuffleOptions = exam.ShuffleOptions,
            IsActive = exam.IsActive,
            TotalQuestions = request.QuestionIds.Count,
            TotalPoints = questions.Sum(x => x.Points),
            CreatedAt = exam.CreatedAt
        };
    }

    public async Task DeleteAsync(Guid id, Guid teacherId, CancellationToken ct)
    {
        var exam = await _context.Exams.FindAsync([id], ct);
        if (exam == null)
            throw new NotFoundException("Ujian tidak ditemukan");

        if (exam.TeacherId != teacherId)
            throw new ForbiddenException("Anda tidak memiliki akses untuk menghapus ujian ini");

        var hasSubmissions = await _context.ExamSessions
            .AnyAsync(x => x.ExamId == id && x.SubmittedAt != null, ct);

        if (hasSubmissions)
            throw new ConflictException("Tidak bisa menghapus ujian yang sudah ada pengumpulan");

        _context.Exams.Remove(exam);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Exam {Id} deleted by teacher {TeacherId}", id, teacherId);
    }

    public async Task<ExamResponse> ActivateAsync(Guid id, Guid teacherId, CancellationToken ct)
    {
        var exam = await _context.Exams
            .Include(x => x.Subject)
            .Include(x => x.ClassRoom)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .Include(x => x.ExamQuestions)
                .ThenInclude(x => x.QuestionBankItem)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (exam == null)
            throw new NotFoundException("Ujian tidak ditemukan");

        if (exam.TeacherId != teacherId)
            throw new ForbiddenException("Anda tidak memiliki akses untuk mengaktifkan ujian ini");

        if (exam.ExamQuestions.Count == 0)
            throw new BadRequestException("Ujian harus memiliki minimal 1 soal");

        exam.IsActive = true;
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Exam {Id} activated by teacher {TeacherId}", id, teacherId);

        return new ExamResponse
        {
            Id = exam.Id,
            SubjectId = exam.SubjectId,
            SubjectName = exam.Subject.Name,
            TeacherId = exam.TeacherId,
            TeacherName = string.Empty,
            ClassRoomId = exam.ClassRoomId,
            ClassRoomName = exam.ClassRoom.Name,
            SemesterId = exam.SemesterId,
            SemesterName = $"{exam.Semester.Type} - {exam.Semester.AcademicYear.Name}",
            Title = exam.Title,
            ExamType = exam.ExamType,
            DurationMinutes = exam.DurationMinutes,
            StartTime = exam.StartTime,
            EndTime = exam.EndTime,
            ShuffleQuestions = exam.ShuffleQuestions,
            ShuffleOptions = exam.ShuffleOptions,
            IsActive = exam.IsActive,
            TotalQuestions = exam.ExamQuestions.Count,
            TotalPoints = exam.ExamQuestions.Sum(x => x.QuestionBankItem.Points),
            CreatedAt = exam.CreatedAt
        };
    }

    public async Task<ExamResponse> DeactivateAsync(Guid id, Guid teacherId, CancellationToken ct)
    {
        var exam = await _context.Exams
            .Include(x => x.Subject)
            .Include(x => x.ClassRoom)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .Include(x => x.ExamQuestions)
                .ThenInclude(x => x.QuestionBankItem)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (exam == null)
            throw new NotFoundException("Ujian tidak ditemukan");

        if (exam.TeacherId != teacherId)
            throw new ForbiddenException("Anda tidak memiliki akses untuk menonaktifkan ujian ini");

        exam.IsActive = false;
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Exam {Id} deactivated by teacher {TeacherId}", id, teacherId);

        return new ExamResponse
        {
            Id = exam.Id,
            SubjectId = exam.SubjectId,
            SubjectName = exam.Subject.Name,
            TeacherId = exam.TeacherId,
            TeacherName = string.Empty,
            ClassRoomId = exam.ClassRoomId,
            ClassRoomName = exam.ClassRoom.Name,
            SemesterId = exam.SemesterId,
            SemesterName = $"{exam.Semester.Type} - {exam.Semester.AcademicYear.Name}",
            Title = exam.Title,
            ExamType = exam.ExamType,
            DurationMinutes = exam.DurationMinutes,
            StartTime = exam.StartTime,
            EndTime = exam.EndTime,
            ShuffleQuestions = exam.ShuffleQuestions,
            ShuffleOptions = exam.ShuffleOptions,
            IsActive = exam.IsActive,
            TotalQuestions = exam.ExamQuestions.Count,
            TotalPoints = exam.ExamQuestions.Sum(x => x.QuestionBankItem.Points),
            CreatedAt = exam.CreatedAt
        };
    }
}
