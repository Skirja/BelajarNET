using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.DTOs.Grading;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BelajarNET.Services.Implementations;

public class ReportCardService : IReportCardService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReportCardService> _logger;

    public ReportCardService(AppDbContext context, ILogger<ReportCardService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ReportCardResponse> GenerateReportCardAsync(Guid studentId, Guid semesterId, CancellationToken ct)
    {
        // Get student with class room assignment
        var student = await _context.Students
            .Include(x => x.StudentClassRooms.Where(scr => scr.SemesterId == semesterId))
                .ThenInclude(x => x.ClassRoom)
            .FirstOrDefaultAsync(x => x.Id == studentId, ct);

        if (student == null)
            throw new NotFoundException($"Student with ID {studentId} not found");

        var classRoom = student.StudentClassRooms.FirstOrDefault()?.ClassRoom;
        if (classRoom == null)
            throw new NotFoundException($"Student is not assigned to any class in this semester");

        // Get semester with academic year
        var semester = await _context.Semesters
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == semesterId, ct);

        if (semester == null)
            throw new NotFoundException($"Semester with ID {semesterId} not found");

        // Get spiritual and social grades
        var spiritualGrade = await _context.SpiritualSocialGrades
            .FirstOrDefaultAsync(x => x.StudentId == studentId &&
                                     x.SemesterId == semesterId &&
                                     x.Type == AttitudeType.Spiritual, ct);

        var socialGrade = await _context.SpiritualSocialGrades
            .FirstOrDefaultAsync(x => x.StudentId == studentId &&
                                     x.SemesterId == semesterId &&
                                     x.Type == AttitudeType.Sosial, ct);

        // Get all subjects with grades for this semester
        var subjects = await GetSubjectGradesAsync(studentId, semesterId, semester.AcademicYearId, ct);

        // Get extracurricular grades
        var extracurriculars = await _context.StudentExtracurriculars
            .Include(x => x.Extracurricular)
            .Where(x => x.StudentId == studentId && x.SemesterId == semesterId && x.Extracurricular != null)
            .Select(x => new ExtracurricularGrade
            {
                Name = x.Extracurricular!.Name,
                Grade = x.Grade ?? "-",
                Description = x.Description
            })
            .ToListAsync(ct);

        // Get attendance summary
        var attendance = await GetAttendanceSummaryAsync(studentId, semesterId, ct);

        return new ReportCardResponse
        {
            Student = new StudentInfo
            {
                Nis = student.Nis,
                Name = student.FullName,
                ClassName = classRoom.Name
            },
            Semester = new SemesterInfo
            {
                Name = semester.Type.ToString(),
                AcademicYear = semester.AcademicYear.Name
            },
            SpiritualGrade = spiritualGrade != null
                ? new AttitudeGrade { Grade = spiritualGrade.Grade, Description = spiritualGrade.Description }
                : null,
            SocialGrade = socialGrade != null
                ? new AttitudeGrade { Grade = socialGrade.Grade, Description = socialGrade.Description }
                : null,
            Subjects = subjects,
            Extracurriculars = extracurriculars,
            Attendance = attendance
        };
    }

    public async Task<List<ReportCardResponse>> GenerateClassReportCardsAsync(
        Guid classRoomId,
        Guid semesterId,
        CancellationToken ct)
    {
        // Get all students in the class for this semester
        var studentIds = await _context.StudentClassRooms
            .Where(x => x.ClassRoomId == classRoomId && x.SemesterId == semesterId)
            .Select(x => x.StudentId)
            .ToListAsync(ct);

        if (!studentIds.Any())
            throw new NotFoundException($"No students found in class {classRoomId} for semester {semesterId}");

        var reportCards = new List<ReportCardResponse>();

        foreach (var studentId in studentIds)
        {
            var reportCard = await GenerateReportCardAsync(studentId, semesterId, ct);
            reportCards.Add(reportCard);
        }

        _logger.LogInformation(
            "Generated {Count} report cards for ClassRoom {ClassRoomId}, Semester {SemesterId}",
            reportCards.Count,
            classRoomId,
            semesterId);

        return reportCards;
    }

    private async Task<List<SubjectGrade>> GetSubjectGradesAsync(
        Guid studentId,
        Guid semesterId,
        Guid academicYearId,
        CancellationToken ct)
    {
        // Get all grades for this student in this semester
        var grades = await _context.Grades
            .Include(x => x.Subject)
            .Include(x => x.GradeComponent)
            .Where(x => x.StudentId == studentId && x.SemesterId == semesterId)
            .ToListAsync(ct);

        if (!grades.Any())
            return [];

        // Get KKM values for all subjects
        var subjectIds = grades.Select(x => x.SubjectId).Distinct().ToList();
        var kkms = await _context.SubjectKkms
            .Where(x => subjectIds.Contains(x.SubjectId) && x.AcademicYearId == academicYearId)
            .ToDictionaryAsync(x => x.SubjectId, x => x.KkmValue, ct);

        // Group by subject
        var subjectGrades = grades
            .GroupBy(x => x.SubjectId)
            .Select(group =>
            {
                var subjectName = group.First().Subject.Name;
                var kkm = kkms.GetValueOrDefault(group.Key, 75); // Default KKM 75 if not set

                var components = group.Select(g => new ComponentGrade
                {
                    Name = g.GradeComponent.Name,
                    Weight = g.GradeComponent.Weight,
                    Score = g.Score
                }).ToList();

                // Calculate final score: sum of (score * weight / 100)
                var finalScore = components.Sum(c => c.Score * (c.Weight / 100m));

                // Determine predicate based on final score and KKM
                var (predicate, description) = GetPredicate(finalScore, kkm);

                return new SubjectGrade
                {
                    SubjectName = subjectName,
                    Kkm = kkm,
                    Components = components,
                    FinalScore = Math.Round(finalScore, 2),
                    Predicate = predicate,
                    Description = description
                };
            })
            .OrderBy(x => x.SubjectName)
            .ToList();

        return subjectGrades;
    }

    private static (string Predicate, string Description) GetPredicate(decimal finalScore, decimal kkm)
    {
        // Predikat berdasarkan spec:
        // A (Sangat Baik): ≥ 92
        // B (Baik): ≥ 83
        // C (Cukup): ≥ KKM
        // D (Kurang): < KKM

        if (finalScore >= 92)
            return ("A", "Sangat Baik");
        if (finalScore >= 83)
            return ("B", "Baik");
        if (finalScore >= kkm)
            return ("C", "Cukup");

        return ("D", "Kurang");
    }

    private async Task<AttendanceSummary> GetAttendanceSummaryAsync(Guid studentId, Guid semesterId, CancellationToken ct)
    {
        var attendances = await _context.StudentAttendances
            .Include(x => x.Schedule)
            .Where(x => x.StudentId == studentId && x.Schedule.SemesterId == semesterId)
            .ToListAsync(ct);

        var present = attendances.Count(x => x.Status == AttendanceStatus.Hadir);
        var sick = attendances.Count(x => x.Status == AttendanceStatus.Sakit);
        var excused = attendances.Count(x => x.Status == AttendanceStatus.Izin);
        var absent = attendances.Count(x => x.Status == AttendanceStatus.Alpha);

        return new AttendanceSummary
        {
            Present = present,
            Sick = sick,
            Excused = excused,
            Absent = absent
        };
    }
}
