using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Student;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class ParentStudentService : IParentStudentService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ParentStudentService> _logger;

    public ParentStudentService(AppDbContext context, ILogger<ParentStudentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ApiResponse<object>> LinkParentToStudentAsync(LinkParentStudentRequest request, CancellationToken ct)
    {
        var parent = await _context.Users
            .FirstOrDefaultAsync(x => x.Id == request.ParentUserId, ct);

        if (parent == null)
            throw new NotFoundException("User orang tua tidak ditemukan");

        if (parent.Role != UserRole.OrangTua)
            throw new BadRequestException("User bukan orang tua");

        var student = await _context.Students
            .FirstOrDefaultAsync(x => x.Id == request.StudentId, ct);

        if (student == null)
            throw new NotFoundException("Siswa tidak ditemukan");

        var existing = await _context.ParentStudents
            .FirstOrDefaultAsync(x =>
                x.ParentUserId == request.ParentUserId &&
                x.StudentId == request.StudentId,
                ct);

        if (existing != null)
            throw new ConflictException("Orang tua sudah terhubung dengan siswa ini");

        var parentStudent = new ParentStudent
        {
            ParentUserId = request.ParentUserId,
            StudentId = request.StudentId
        };

        _context.ParentStudents.Add(parentStudent);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Parent {ParentId} linked to student {StudentId}", 
            request.ParentUserId, request.StudentId);

        return new ApiResponse<object>(true, "Orang tua berhasil dihubungkan dengan siswa", null);
    }

    public async Task<ApiResponse<object>> UnlinkParentFromStudentAsync(Guid parentUserId, Guid studentId, CancellationToken ct)
    {
        var parentStudent = await _context.ParentStudents
            .FirstOrDefaultAsync(x =>
                x.ParentUserId == parentUserId &&
                x.StudentId == studentId,
                ct);

        if (parentStudent == null)
            throw new NotFoundException("Hubungan orang tua-siswa tidak ditemukan");

        _context.ParentStudents.Remove(parentStudent);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Parent {ParentId} unlinked from student {StudentId}", 
            parentUserId, studentId);

        return new ApiResponse<object>(true, "Hubungan orang tua-siswa berhasil dihapus", null);
    }

    public async Task<ApiResponse<List<StudentResponse>>> GetChildrenByParentIdAsync(Guid parentUserId, CancellationToken ct)
    {
        var studentIds = await _context.ParentStudents
            .Where(x => x.ParentUserId == parentUserId)
            .Select(x => x.StudentId)
            .ToListAsync(ct);

        var students = await _context.Students
            .Include(x => x.User)
            .Where(x => studentIds.Contains(x.Id))
            .OrderBy(x => x.FullName)
            .ToListAsync(ct);

        var responses = new List<StudentResponse>();
        foreach (var student in students)
        {
            var currentClass = await _context.StudentClassRooms
                .Include(x => x.ClassRoom)
                .Where(x => x.StudentId == student.Id)
                .OrderByDescending(x => x.AcademicYearId)
                .ThenByDescending(x => x.SemesterId)
                .Select(x => x.ClassRoom!.Name)
                .FirstOrDefaultAsync(ct);

            responses.Add(new StudentResponse
            {
                Id = student.Id,
                UserId = student.UserId,
                Nis = student.Nis,
                Nisn = student.Nisn,
                FullName = student.FullName,
                Gender = student.Gender,
                PlaceOfBirth = student.PlaceOfBirth,
                DateOfBirth = student.DateOfBirth,
                Religion = student.Religion,
                Address = student.Address,
                Phone = student.Phone,
                Email = student.Email,
                FatherName = student.FatherName,
                MotherName = student.MotherName,
                ParentOccupation = student.ParentOccupation,
                ParentIncome = student.ParentIncome,
                PreviousSchool = student.PreviousSchool,
                PhotoPath = student.PhotoPath,
                EnrollmentYear = student.EnrollmentYear,
                Status = student.Status,
                CurrentClassName = currentClass,
                CreatedAt = student.CreatedAt
            });
        }

        return new ApiResponse<List<StudentResponse>>(true, "Data anak berhasil diambil", responses);
    }
}
