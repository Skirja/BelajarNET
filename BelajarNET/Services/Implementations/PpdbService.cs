using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Ppdb;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class PpdbService : IPpdbService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly NisGenerator _nisGenerator;
    private readonly ILogger<PpdbService> _logger;

    public PpdbService(
        AppDbContext context,
        IMapper mapper,
        UserManager<ApplicationUser> userManager,
        NisGenerator nisGenerator,
        ILogger<PpdbService> logger)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
        _nisGenerator = nisGenerator;
        _logger = logger;
    }

    public async Task<ApiResponse<PpdbRegistrationResponse>> RegisterAsync(
        RegisterPpdbRequest request,
        List<(string documentType, string filePath, string fileName)> documents,
        CancellationToken ct)
    {
        var academicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(x => x.Id == request.AcademicYearId && x.IsActive, ct);

        if (academicYear == null)
            throw new NotFoundException("Tahun akademik tidak ditemukan atau tidak aktif");

        var registrationNumber = await GenerateRegistrationNumberAsync(request.AcademicYearId, ct);

        var registration = new PpdbRegistration
        {
            AcademicYearId = request.AcademicYearId,
            RegistrationNumber = registrationNumber,
            FullName = request.FullName,
            Gender = request.Gender,
            PlaceOfBirth = request.PlaceOfBirth,
            DateOfBirth = request.DateOfBirth,
            Religion = request.Religion,
            Address = request.Address,
            Phone = request.Phone,
            ParentName = request.ParentName,
            ParentPhone = request.ParentPhone,
            PreviousSchool = request.PreviousSchool,
            Status = PpdbStatus.Registered
        };

        _context.PpdbRegistrations.Add(registration);

        foreach (var (documentType, filePath, fileName) in documents)
        {
            var document = new PpdbDocument
            {
                PpdbRegistrationId = registration.Id,
                DocumentType = documentType,
                FilePath = filePath,
                FileName = fileName
            };
            _context.PpdbDocuments.Add(document);
        }

        await _context.SaveChangesAsync(ct);

        var response = await GetByIdInternalAsync(registration.Id, ct);
        return new ApiResponse<PpdbRegistrationResponse>(true, "Pendaftaran berhasil", response);
    }

    public async Task<ApiResponse<PpdbRegistrationResponse>> GetByRegistrationNumberAsync(string registrationNumber, CancellationToken ct)
    {
        var registration = await _context.PpdbRegistrations
            .Include(x => x.AcademicYear)
            .Include(x => x.Documents)
            .FirstOrDefaultAsync(x => x.RegistrationNumber == registrationNumber, ct);

        if (registration == null)
            throw new NotFoundException($"Pendaftaran dengan nomor {registrationNumber} tidak ditemukan");

        var response = MapToResponse(registration);
        return new ApiResponse<PpdbRegistrationResponse>(true, "Data ditemukan", response);
    }

    public async Task<ApiResponse<PagedResult<PpdbRegistrationResponse>>> GetAllAsync(
        Guid? academicYearId,
        PpdbStatus? status,
        string? search,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.PpdbRegistrations
            .Include(x => x.AcademicYear)
            .Include(x => x.Documents)
            .AsQueryable();

        if (academicYearId.HasValue)
            query = query.Where(x => x.AcademicYearId == academicYearId.Value);

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.FullName.Contains(search) ||
                x.RegistrationNumber.Contains(search) ||
                x.ParentName.Contains(search));
        }

        query = query.OrderByDescending(x => x.CreatedAt);

        var result = await PaginationHelper.CreatePagedResultAsync(
            query,
            page,
            pageSize,
            MapToResponse,
            ct);

        return new ApiResponse<PagedResult<PpdbRegistrationResponse>>(true, "Data berhasil diambil", result);
    }

    public async Task<ApiResponse<PpdbRegistrationResponse>> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var response = await GetByIdInternalAsync(id, ct);
        return new ApiResponse<PpdbRegistrationResponse>(true, "Data ditemukan", response);
    }

    public async Task<ApiResponse<PpdbRegistrationResponse>> UpdateStatusAsync(
        Guid id,
        UpdatePpdbStatusRequest request,
        CancellationToken ct)
    {
        var registration = await _context.PpdbRegistrations
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (registration == null)
            throw new NotFoundException("Pendaftaran tidak ditemukan");

        if (request.Status == PpdbStatus.Rejected && string.IsNullOrWhiteSpace(request.RejectionReason))
            throw new BadRequestException("Alasan penolakan harus diisi");

        registration.Status = request.Status;
        registration.RejectionReason = request.RejectionReason;

        await _context.SaveChangesAsync(ct);

        var response = await GetByIdInternalAsync(id, ct);
        return new ApiResponse<PpdbRegistrationResponse>(true, "Status berhasil diupdate", response);
    }

    public async Task<ApiResponse<object>> PlaceStudentAsync(PlaceStudentRequest request, CancellationToken ct)
    {
        var registration = await _context.PpdbRegistrations
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == request.PpdbRegistrationId, ct);

        if (registration == null)
            throw new NotFoundException("Pendaftaran tidak ditemukan");

        if (registration.Status != PpdbStatus.ReRegistered)
            throw new BadRequestException("Hanya pendaftar yang sudah daftar ulang yang dapat ditempatkan");

        var classRoom = await _context.ClassRooms
            .FirstOrDefaultAsync(x => x.Id == request.ClassRoomId, ct);

        if (classRoom == null)
            throw new NotFoundException("Kelas tidak ditemukan");

        var currentCount = await _context.StudentClassRooms
            .CountAsync(x => x.ClassRoomId == request.ClassRoomId, ct);

        if (currentCount >= classRoom.Capacity)
            throw new ConflictException($"Kelas sudah penuh (kapasitas {classRoom.Capacity} siswa)");

        var user = new ApplicationUser
        {
            UserName = request.Username,
            Email = request.Email,
            FullName = registration.FullName,
            Role = UserRole.Siswa,
            IsActive = true
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
            throw new BadRequestException($"Gagal membuat user: {errors}");
        }

        var nis = await _nisGenerator.GenerateNisAsync(registration.AcademicYear!.StartDate.Year, classRoom.GradeLevel, ct);

        var student = new Student
        {
            UserId = user.Id,
            Nis = nis,
            Nisn = request.Nisn,
            FullName = registration.FullName,
            Gender = registration.Gender,
            PlaceOfBirth = registration.PlaceOfBirth,
            DateOfBirth = registration.DateOfBirth,
            Religion = registration.Religion,
            Address = registration.Address,
            Phone = registration.Phone,
            Email = request.Email,
            PreviousSchool = registration.PreviousSchool,
            EnrollmentYear = registration.AcademicYear.StartDate.Year,
            Status = StudentStatus.Active
        };

        _context.Students.Add(student);

        var activeSemester = await _context.Semesters
            .FirstOrDefaultAsync(x => x.AcademicYearId == registration.AcademicYearId && x.IsActive, ct);

        if (activeSemester == null)
            throw new NotFoundException("Semester aktif tidak ditemukan");

        var studentClassRoom = new StudentClassRoom
        {
            StudentId = student.Id,
            ClassRoomId = request.ClassRoomId,
            AcademicYearId = registration.AcademicYearId,
            SemesterId = activeSemester.Id
        };

        _context.StudentClassRooms.Add(studentClassRoom);

        registration.Status = PpdbStatus.Placed;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Student placed: NIS={Nis}, Name={Name}, Class={Class}", 
            nis, student.FullName, classRoom.Name);

        return new ApiResponse<object>(true, $"Siswa berhasil ditempatkan dengan NIS: {nis}", new { Nis = nis });
    }

    private async Task<string> GenerateRegistrationNumberAsync(Guid academicYearId, CancellationToken ct)
    {
        var year = DateTime.Now.Year.ToString();
        var lastNumber = await _context.PpdbRegistrations
            .Where(x => x.AcademicYearId == academicYearId)
            .OrderByDescending(x => x.RegistrationNumber)
            .Select(x => x.RegistrationNumber)
            .FirstOrDefaultAsync(ct);

        int sequence = 1;
        if (lastNumber != null && lastNumber.StartsWith("PPDB"))
        {
            var parts = lastNumber.Split('-');
            if (parts.Length == 3 && int.TryParse(parts[2], out int parsed))
            {
                sequence = parsed + 1;
            }
        }

        return $"PPDB-{year}-{sequence:D4}";
    }

    private async Task<PpdbRegistrationResponse> GetByIdInternalAsync(Guid id, CancellationToken ct)
    {
        var registration = await _context.PpdbRegistrations
            .Include(x => x.AcademicYear)
            .Include(x => x.Documents)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (registration == null)
            throw new NotFoundException("Pendaftaran tidak ditemukan");

        return MapToResponse(registration);
    }

    private PpdbRegistrationResponse MapToResponse(PpdbRegistration registration)
    {
        return new PpdbRegistrationResponse
        {
            Id = registration.Id,
            AcademicYearId = registration.AcademicYearId,
            AcademicYearName = registration.AcademicYear?.Name ?? string.Empty,
            RegistrationNumber = registration.RegistrationNumber,
            FullName = registration.FullName,
            Gender = registration.Gender,
            PlaceOfBirth = registration.PlaceOfBirth,
            DateOfBirth = registration.DateOfBirth,
            Religion = registration.Religion,
            Address = registration.Address,
            Phone = registration.Phone,
            ParentName = registration.ParentName,
            ParentPhone = registration.ParentPhone,
            PreviousSchool = registration.PreviousSchool,
            Status = registration.Status,
            RejectionReason = registration.RejectionReason,
            Documents = registration.Documents.Select(d => new PpdbDocumentResponse
            {
                Id = d.Id,
                DocumentType = d.DocumentType,
                FilePath = d.FilePath,
                FileName = d.FileName
            }).ToList(),
            CreatedAt = registration.CreatedAt
        };
    }
}
