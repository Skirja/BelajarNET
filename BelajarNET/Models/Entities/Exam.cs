using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

public class Exam : BaseEntity
{
    public Guid SubjectId { get; set; }
    public Guid TeacherId { get; set; }
    public Guid ClassRoomId { get; set; }
    public Guid SemesterId { get; set; }
    public string Title { get; set; } = string.Empty;
    public ExamType ExamType { get; set; }
    public int DurationMinutes { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public bool ShuffleQuestions { get; set; }
    public bool ShuffleOptions { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties
    public Subject Subject { get; set; } = null!;
    public Teacher Teacher { get; set; } = null!;
    public ClassRoom ClassRoom { get; set; } = null!;
    public Semester Semester { get; set; } = null!;
    public ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
    public ICollection<ExamSession> ExamSessions { get; set; } = new List<ExamSession>();
}
