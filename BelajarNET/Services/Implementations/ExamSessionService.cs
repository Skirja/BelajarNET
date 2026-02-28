using System.Text.Json;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.DTOs.Elearning;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class ExamSessionService : IExamSessionService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ExamSessionService> _logger;

    public ExamSessionService(AppDbContext context, ILogger<ExamSessionService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<ExamResponse>> GetAvailableExamsAsync(Guid studentId, CancellationToken ct)
    {
        var student = await _context.Students
            .Include(x => x.StudentClassRooms)
                .ThenInclude(x => x.Semester)
            .FirstOrDefaultAsync(x => x.Id == studentId, ct);

        if (student == null)
            throw new NotFoundException("Siswa tidak ditemukan");

        var activeClassRoom = student.StudentClassRooms
            .FirstOrDefault(x => x.Semester != null && x.Semester.IsActive);

        if (activeClassRoom == null)
            return new List<ExamResponse>();

        var now = DateTimeOffset.UtcNow;

        var exams = await _context.Exams
            .Include(x => x.Subject)
            .Include(x => x.Teacher)
            .Include(x => x.ClassRoom)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .Include(x => x.ExamQuestions)
                .ThenInclude(x => x.QuestionBankItem)
            .Where(x => x.ClassRoomId == activeClassRoom.ClassRoomId
                && x.IsActive
                && x.StartTime <= now
                && x.EndTime >= now)
            .ToListAsync(ct);

        return exams.Select(entity => new ExamResponse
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
        }).ToList();
    }

    public async Task<StartExamResponse> StartExamAsync(Guid examId, Guid studentId, CancellationToken ct)
    {
        var exam = await _context.Exams
            .Include(x => x.ExamQuestions)
                .ThenInclude(x => x.QuestionBankItem)
            .FirstOrDefaultAsync(x => x.Id == examId, ct);

        if (exam == null)
            throw new NotFoundException("Ujian tidak ditemukan");

        if (!exam.IsActive)
            throw new BadRequestException("Ujian belum aktif");

        var now = DateTimeOffset.UtcNow;
        if (now < exam.StartTime)
            throw new BadRequestException("Ujian belum dimulai");

        if (now > exam.EndTime)
            throw new BadRequestException("Ujian sudah berakhir");

        var existingSession = await _context.ExamSessions
            .FirstOrDefaultAsync(x => x.ExamId == examId && x.StudentId == studentId, ct);

        if (existingSession != null)
        {
            if (existingSession.SubmittedAt != null)
                throw new ConflictException("Anda sudah mengumpulkan ujian ini");

            throw new ConflictException("Anda sudah memulai ujian ini. Gunakan token yang sudah ada.");
        }

        var token = Guid.NewGuid().ToString("N");
        var startedAt = DateTimeOffset.UtcNow;

        var questions = exam.ExamQuestions.OrderBy(x => x.OrderIndex).ToList();

        List<Guid> questionOrder;
        if (exam.ShuffleQuestions)
        {
            var random = new Random();
            questionOrder = questions.Select(x => x.Id).OrderBy(_ => random.Next()).ToList();
        }
        else
        {
            questionOrder = questions.Select(x => x.Id).ToList();
        }

        Dictionary<Guid, List<string>> optionOrders = new();
        if (exam.ShuffleOptions)
        {
            var random = new Random();
            foreach (var q in questions.Where(x => x.QuestionBankItem.QuestionType == QuestionType.MultipleChoice))
            {
                var options = new List<string> { "A", "B", "C", "D", "E" };
                optionOrders[q.Id] = options.OrderBy(_ => random.Next()).ToList();
            }
        }

        var session = new ExamSession
        {
            ExamId = examId,
            StudentId = studentId,
            Token = token,
            StartedAt = startedAt,
            QuestionOrder = JsonSerializer.Serialize(questionOrder),
            OptionOrders = exam.ShuffleOptions ? JsonSerializer.Serialize(optionOrders) : null
        };

        _context.ExamSessions.Add(session);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Student {StudentId} started exam {ExamId}", studentId, examId);

        var response = new StartExamResponse
        {
            SessionId = session.Id,
            Token = session.Token,
            ExamId = exam.Id,
            ExamTitle = exam.Title,
            DurationMinutes = exam.DurationMinutes,
            StartedAt = startedAt,
            MustSubmitBefore = startedAt.AddMinutes(exam.DurationMinutes),
            Questions = new List<ExamSessionQuestion>()
        };

        var displayOrder = 1;
        foreach (var qId in questionOrder)
        {
            var examQuestion = questions.First(x => x.Id == qId);
            var q = examQuestion.QuestionBankItem;

            var sessionQuestion = new ExamSessionQuestion
            {
                ExamQuestionId = examQuestion.Id,
                DisplayOrder = displayOrder++,
                QuestionType = q.QuestionType,
                QuestionText = q.QuestionText,
                QuestionImagePath = q.QuestionImagePath,
                Points = q.Points
            };

            if (q.QuestionType == QuestionType.MultipleChoice)
            {
                List<string> optOrder;
                if (exam.ShuffleOptions && optionOrders.ContainsKey(examQuestion.Id))
                {
                    optOrder = optionOrders[examQuestion.Id];
                }
                else
                {
                    optOrder = new List<string> { "A", "B", "C", "D", "E" };
                }

                sessionQuestion.Options = new List<ExamOption>();
                foreach (var label in optOrder)
                {
                    var text = label switch
                    {
                        "A" => q.OptionA,
                        "B" => q.OptionB,
                        "C" => q.OptionC,
                        "D" => q.OptionD,
                        "E" => q.OptionE,
                        _ => null
                    };

                    if (!string.IsNullOrEmpty(text))
                    {
                        sessionQuestion.Options.Add(new ExamOption
                        {
                            Label = label,
                            Text = text
                        });
                    }
                }
            }

            response.Questions.Add(sessionQuestion);
        }

        return response;
    }

    public async Task<ExamSessionResponse?> GetSessionAsync(Guid sessionId, Guid userId, bool isAdmin, CancellationToken ct)
    {
        var session = await _context.ExamSessions
            .Include(x => x.Exam)
            .Include(x => x.Student)
            .Include(x => x.ExamAnswers)
            .FirstOrDefaultAsync(x => x.Id == sessionId, ct);

        if (session == null)
            return null;

        if (!isAdmin && session.Student.UserId != userId)
            throw new ForbiddenException("Anda tidak memiliki akses ke sesi ujian ini");

        return new ExamSessionResponse
        {
            Id = session.Id,
            ExamId = session.ExamId,
            ExamTitle = session.Exam.Title,
            StudentId = session.StudentId,
            StudentName = session.Student.FullName,
            StudentNis = session.Student.Nis,
            StartedAt = session.StartedAt,
            SubmittedAt = session.SubmittedAt,
            IsAutoSubmitted = session.IsAutoSubmitted,
            TotalScore = session.TotalScore,
            TotalAnswered = session.ExamAnswers.Count,
            TotalQuestions = await _context.ExamQuestions.CountAsync(x => x.ExamId == session.ExamId, ct)
        };
    }

    public async Task SaveAnswerAsync(Guid sessionId, SubmitAnswerRequest request, Guid studentId, CancellationToken ct)
    {
        var session = await _context.ExamSessions
            .Include(x => x.Exam)
            .Include(x => x.Student)
            .FirstOrDefaultAsync(x => x.Id == sessionId, ct);

        if (session == null)
            throw new NotFoundException("Sesi ujian tidak ditemukan");

        if (session.StudentId != studentId)
            throw new ForbiddenException("Anda tidak memiliki akses ke sesi ujian ini");

        if (session.SubmittedAt != null)
            throw new ConflictException("Ujian sudah dikumpulkan");

        var now = DateTimeOffset.UtcNow;
        var deadline = session.StartedAt!.Value.AddMinutes(session.Exam.DurationMinutes);
        if (now > deadline)
            throw new BadRequestException("Waktu ujian sudah habis");

        var examQuestion = await _context.ExamQuestions
            .Include(x => x.QuestionBankItem)
            .FirstOrDefaultAsync(x => x.Id == request.ExamQuestionId && x.ExamId == session.ExamId, ct);

        if (examQuestion == null)
            throw new NotFoundException("Soal tidak ditemukan dalam ujian ini");

        var existingAnswer = await _context.ExamAnswers
            .FirstOrDefaultAsync(x => x.ExamSessionId == sessionId && x.ExamQuestionId == request.ExamQuestionId, ct);

        if (existingAnswer != null)
        {
            existingAnswer.SelectedOption = request.SelectedOption;
            existingAnswer.EssayAnswer = request.EssayAnswer;
        }
        else
        {
            var answer = new ExamAnswer
            {
                ExamSessionId = sessionId,
                ExamQuestionId = request.ExamQuestionId,
                SelectedOption = request.SelectedOption,
                EssayAnswer = request.EssayAnswer
            };
            _context.ExamAnswers.Add(answer);
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Answer saved for session {SessionId} question {QuestionId}", sessionId, request.ExamQuestionId);
    }

    public async Task<ExamSessionResponse> SubmitExamAsync(Guid sessionId, Guid studentId, CancellationToken ct)
    {
        var session = await _context.ExamSessions
            .Include(x => x.Exam)
            .Include(x => x.Student)
            .Include(x => x.ExamAnswers)
                .ThenInclude(x => x.ExamQuestion)
                    .ThenInclude(x => x.QuestionBankItem)
            .FirstOrDefaultAsync(x => x.Id == sessionId, ct);

        if (session == null)
            throw new NotFoundException("Sesi ujian tidak ditemukan");

        if (session.StudentId != studentId)
            throw new ForbiddenException("Anda tidak memiliki akses ke sesi ujian ini");

        if (session.SubmittedAt != null)
            throw new ConflictException("Ujian sudah dikumpulkan");

        var now = DateTimeOffset.UtcNow;
        var deadline = session.StartedAt!.Value.AddMinutes(session.Exam.DurationMinutes);
        var isAutoSubmitted = now > deadline;

        session.SubmittedAt = now;
        session.IsAutoSubmitted = isAutoSubmitted;

        decimal totalScore = 0;

        foreach (var answer in session.ExamAnswers)
        {
            var question = answer.ExamQuestion.QuestionBankItem;

            if (question.QuestionType == QuestionType.MultipleChoice)
            {
                if (!string.IsNullOrEmpty(answer.SelectedOption) && answer.SelectedOption == question.CorrectAnswer)
                {
                    answer.IsCorrect = true;
                    answer.Score = question.Points;
                    totalScore += question.Points;
                }
                else
                {
                    answer.IsCorrect = false;
                    answer.Score = 0;
                }
            }
            else
            {
                answer.IsCorrect = null;
                answer.Score = null;
            }
        }

        session.TotalScore = totalScore;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Exam session {SessionId} submitted by student {StudentId}, score: {Score}",
            sessionId, studentId, totalScore);

        return new ExamSessionResponse
        {
            Id = session.Id,
            ExamId = session.ExamId,
            ExamTitle = session.Exam.Title,
            StudentId = session.StudentId,
            StudentName = session.Student.FullName,
            StudentNis = session.Student.Nis,
            StartedAt = session.StartedAt,
            SubmittedAt = session.SubmittedAt,
            IsAutoSubmitted = session.IsAutoSubmitted,
            TotalScore = session.TotalScore,
            TotalAnswered = session.ExamAnswers.Count,
            TotalQuestions = await _context.ExamQuestions.CountAsync(x => x.ExamId == session.ExamId, ct)
        };
    }

    public async Task GradeEssayAsync(Guid sessionId, GradeEssayRequest request, Guid teacherId, CancellationToken ct)
    {
        var session = await _context.ExamSessions
            .Include(x => x.Exam)
            .FirstOrDefaultAsync(x => x.Id == sessionId, ct);

        if (session == null)
            throw new NotFoundException("Sesi ujian tidak ditemukan");

        if (session.Exam.TeacherId != teacherId)
            throw new ForbiddenException("Anda tidak memiliki akses untuk menilai ujian ini");

        if (session.SubmittedAt == null)
            throw new BadRequestException("Ujian belum dikumpulkan");

        var answer = await _context.ExamAnswers
            .Include(x => x.ExamQuestion)
                .ThenInclude(x => x.QuestionBankItem)
            .FirstOrDefaultAsync(x => x.Id == request.ExamAnswerId && x.ExamSessionId == sessionId, ct);

        if (answer == null)
            throw new NotFoundException("Jawaban tidak ditemukan");

        if (answer.ExamQuestion.QuestionBankItem.QuestionType != QuestionType.Essay)
            throw new BadRequestException("Hanya bisa menilai soal esai");

        if (request.Score > answer.ExamQuestion.QuestionBankItem.Points)
            throw new BadRequestException($"Nilai tidak boleh lebih dari {answer.ExamQuestion.QuestionBankItem.Points}");

        answer.Score = request.Score;
        answer.IsCorrect = request.Score > 0;
        answer.GradedByTeacherId = teacherId;
        answer.GradedAt = DateTimeOffset.UtcNow;

        var allAnswers = await _context.ExamAnswers
            .Include(x => x.ExamQuestion)
                .ThenInclude(x => x.QuestionBankItem)
            .Where(x => x.ExamSessionId == sessionId)
            .ToListAsync(ct);

        session.TotalScore = allAnswers.Where(x => x.Score.HasValue).Sum(x => x.Score!.Value);

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Essay answer {AnswerId} graded by teacher {TeacherId} with score {Score}",
            request.ExamAnswerId, teacherId, request.Score);
    }

    public async Task<ExamSubmissionsResponse> GetSubmissionsByExamIdAsync(Guid examId, Guid teacherId, bool isAdmin, CancellationToken ct)
    {
        var exam = await _context.Exams
            .Include(x => x.ExamQuestions)
                .ThenInclude(x => x.QuestionBankItem)
            .FirstOrDefaultAsync(x => x.Id == examId, ct);

        if (exam == null)
            throw new NotFoundException("Ujian tidak ditemukan");

        if (!isAdmin && exam.TeacherId != teacherId)
            throw new ForbiddenException("Anda tidak memiliki akses ke ujian ini");

        var essayQuestions = exam.ExamQuestions
            .Where(x => x.QuestionBankItem.QuestionType == QuestionType.Essay)
            .Select(x => new EssayQuestionDto
            {
                Id = x.Id,
                Text = x.QuestionBankItem.QuestionText,
                Points = x.QuestionBankItem.Points
            })
            .ToList();

        var classRoomStudents = await _context.StudentClassRooms
            .Include(x => x.Student)
            .Where(x => x.ClassRoomId == exam.ClassRoomId)
            .Select(x => x.StudentId)
            .ToListAsync(ct);

        var sessions = await _context.ExamSessions
            .Include(x => x.Student)
            .Include(x => x.ExamAnswers)
                .ThenInclude(x => x.ExamQuestion)
                    .ThenInclude(x => x.QuestionBankItem)
            .Where(x => x.ExamId == examId)
            .ToListAsync(ct);

        var essayQuestionIds = essayQuestions.Select(x => x.Id).ToHashSet();

        var submissions = sessions.Select(session =>
        {
            var essayAnswers = session.ExamAnswers
                .Where(a => essayQuestionIds.Contains(a.ExamQuestionId))
                .Select(a => new EssayAnswerDto
                {
                    AnswerId = a.Id,
                    QuestionId = a.ExamQuestionId,
                    QuestionText = a.ExamQuestion.QuestionBankItem.QuestionText,
                    MaxPoints = a.ExamQuestion.QuestionBankItem.Points,
                    EssayAnswer = a.EssayAnswer,
                    Score = a.Score,
                    IsGraded = a.Score.HasValue
                })
                .ToList();

            return new ExamSubmissionDto
            {
                SessionId = session.Id,
                StudentId = session.StudentId,
                StudentName = session.Student.FullName,
                StudentNis = session.Student.Nis,
                SubmittedAt = session.SubmittedAt,
                TotalScore = session.TotalScore,
                EssayAnswers = essayAnswers
            };
        }).ToList();

        var gradedCount = sessions.Count(s => s.ExamAnswers.Any(a => essayQuestionIds.Contains(a.ExamQuestionId) && a.Score.HasValue));

        return new ExamSubmissionsResponse
        {
            ExamId = exam.Id,
            ExamTitle = exam.Title,
            EssayQuestions = essayQuestions,
            Submissions = submissions,
            TotalStudents = classRoomStudents.Count,
            SubmittedCount = sessions.Count(s => s.SubmittedAt.HasValue),
            GradedCount = gradedCount
        };
    }
}
