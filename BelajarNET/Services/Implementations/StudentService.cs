using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Student;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class StudentService : IStudentService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<StudentService> _logger;

    public StudentService(AppDbContext context, IMapper mapper, ILogger<StudentService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<PagedResult<StudentResponse>>> GetAllAsync(
        Guid? classRoomId,
        string? search,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.Students
            .Include(x => x.User)
            .AsQueryable();

        if (classRoomId.HasValue)
        {
            var studentIds = await _context.StudentClassRooms
                .Where(x => x.ClassRoomId == classRoomId.Value)
                .Select(x => x.StudentId)
                .ToListAsync(ct);

            query = query.Where(x => studentIds.Contains(x.Id));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Nis.Contains(search) ||
                x.FullName.Contains(search) ||
                (x.Nisn != null && x.Nisn.Contains(search)));
        }

        query = query.OrderBy(x => x.Nis);

        var result = await PaginationHelper.CreatePagedResultAsync(
            query,
            page,
            pageSize,
            MapToResponse,
            ct);

        return new ApiResponse<PagedResult<StudentResponse>>(true, "Data siswa berhasil diambil", result);
    }

    public async Task<ApiResponse<StudentResponse>> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var student = await _context.Students
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (student == null)
            throw new NotFoundException("Siswa tidak ditemukan");

        var response = await MapToResponseWithClassAsync(student, ct);
        return new ApiResponse<StudentResponse>(true, "Data siswa ditemukan", response);
    }

    public async Task<ApiResponse<StudentResponse>> UpdateAsync(Guid id, UpdateStudentRequest request, CancellationToken ct)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (student == null)
            throw new NotFoundException("Siswa tidak ditemukan");

        student.Nisn = request.Nisn;
        student.FullName = request.FullName;
        student.PlaceOfBirth = request.PlaceOfBirth;
        student.DateOfBirth = request.DateOfBirth;
        student.Religion = request.Religion;
        student.Address = request.Address;
        student.Phone = request.Phone;
        student.Email = request.Email;
        student.FatherName = request.FatherName;
        student.MotherName = request.MotherName;
        student.ParentOccupation = request.ParentOccupation;
        student.ParentIncome = request.ParentIncome;
        student.Status = request.Status;

        await _context.SaveChangesAsync(ct);

        var response = await MapToResponseWithClassAsync(student, ct);
        return new ApiResponse<StudentResponse>(true, "Data siswa berhasil diupdate", response);
    }

    public async Task<ApiResponse<object>> AssignClassAsync(AssignClassRequest request, CancellationToken ct)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(x => x.Id == request.StudentId, ct);

        if (student == null)
            throw new NotFoundException("Siswa tidak ditemukan");

        var classRoom = await _context.ClassRooms
            .FirstOrDefaultAsync(x => x.Id == request.ClassRoomId, ct);

        if (classRoom == null)
            throw new NotFoundException("Kelas tidak ditemukan");

        var currentCount = await _context.StudentClassRooms
            .CountAsync(x => x.ClassRoomId == request.ClassRoomId && 
                           x.AcademicYearId == request.AcademicYearId &&
                           x.SemesterId == request.SemesterId, ct);

        if (currentCount >= classRoom.Capacity)
            throw new ConflictException($"Kelas sudah penuh (kapasitas {classRoom.Capacity} siswa)");

        var existing = await _context.StudentClassRooms
            .FirstOrDefaultAsync(x =>
                x.StudentId == request.StudentId &&
                x.AcademicYearId == request.AcademicYearId &&
                x.SemesterId == request.SemesterId,
                ct);

        if (existing != null)
            throw new ConflictException("Siswa sudah memiliki kelas untuk semester ini");

        var studentClassRoom = new StudentClassRoom
        {
            StudentId = request.StudentId,
            ClassRoomId = request.ClassRoomId,
            AcademicYearId = request.AcademicYearId,
            SemesterId = request.SemesterId
        };

        _context.StudentClassRooms.Add(studentClassRoom);
        await _context.SaveChangesAsync(ct);

        return new ApiResponse<object>(true, "Siswa berhasil ditempatkan ke kelas", null);
    }

    public async Task<ApiResponse<List<StudentResponse>>> GetByClassRoomAsync(Guid classRoomId, CancellationToken ct)
    {
        var studentIds = await _context.StudentClassRooms
            .Where(x => x.ClassRoomId == classRoomId)
            .Select(x => x.StudentId)
            .Distinct()
            .ToListAsync(ct);

        var students = await _context.Students
            .Include(x => x.User)
            .Where(x => studentIds.Contains(x.Id))
            .OrderBy(x => x.FullName)
            .ToListAsync(ct);

        var responses = new List<StudentResponse>();
        foreach (var student in students)
        {
            responses.Add(await MapToResponseWithClassAsync(student, ct));
        }

        return new ApiResponse<List<StudentResponse>>(true, "Data siswa berhasil diambil", responses);
    }

    private StudentResponse MapToResponse(Student student)
    {
        return new StudentResponse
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
            CreatedAt = student.CreatedAt
        };
    }

    private async Task<StudentResponse> MapToResponseWithClassAsync(Student student, CancellationToken ct)
    {
        var currentClass = await _context.StudentClassRooms
            .Include(x => x.ClassRoom)
            .Where(x => x.StudentId == student.Id)
            .OrderByDescending(x => x.AcademicYearId)
            .ThenByDescending(x => x.SemesterId)
            .Select(x => x.ClassRoom!.Name)
            .FirstOrDefaultAsync(ct);

        var response = MapToResponse(student);
        return response with { CurrentClassName = currentClass };
    }
}
