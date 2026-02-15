using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Teacher;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class TeacherService : ITeacherService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<TeacherService> _logger;

    public TeacherService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        ILogger<TeacherService> logger)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<PagedResult<TeacherResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        var query = _context.Teachers
            .Include(x => x.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => x.FullName.Contains(search) || 
                                     (x.Nip != null && x.Nip.Contains(search)) ||
                                     (x.Email != null && x.Email.Contains(search)));
        }

        return await PaginationHelper.CreatePagedResultAsync(
            query.OrderBy(x => x.FullName),
            page,
            pageSize,
            entity => new TeacherResponse
            {
                Id = entity.Id,
                UserId = entity.UserId,
                Nip = entity.Nip,
                Nuptk = entity.Nuptk,
                FullName = entity.FullName,
                Gender = entity.Gender,
                GenderName = entity.Gender.ToString(),
                PlaceOfBirth = entity.PlaceOfBirth,
                DateOfBirth = entity.DateOfBirth,
                Address = entity.Address,
                Phone = entity.Phone,
                Email = entity.Email,
                LastEducation = entity.LastEducation,
                EmploymentStatus = entity.EmploymentStatus,
                PhotoPath = entity.PhotoPath,
                Username = entity.User.UserName!,
                IsActive = entity.User.IsActive,
                CreatedAt = entity.CreatedAt
            },
            ct);
    }

    public async Task<TeacherResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Teachers
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null) return null;

        return new TeacherResponse
        {
            Id = entity.Id,
            UserId = entity.UserId,
            Nip = entity.Nip,
            Nuptk = entity.Nuptk,
            FullName = entity.FullName,
            Gender = entity.Gender,
            GenderName = entity.Gender.ToString(),
            PlaceOfBirth = entity.PlaceOfBirth,
            DateOfBirth = entity.DateOfBirth,
            Address = entity.Address,
            Phone = entity.Phone,
            Email = entity.Email,
            LastEducation = entity.LastEducation,
            EmploymentStatus = entity.EmploymentStatus,
            PhotoPath = entity.PhotoPath,
            Username = entity.User.UserName!,
            IsActive = entity.User.IsActive,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<TeacherResponse> CreateAsync(CreateTeacherRequest request, CancellationToken ct)
    {
        var usernameExists = await _userManager.FindByNameAsync(request.Username);
        if (usernameExists is not null)
        {
            throw new ConflictException($"Username '{request.Username}' sudah digunakan");
        }

        var emailExists = await _userManager.FindByEmailAsync(request.Email);
        if (emailExists is not null)
        {
            throw new ConflictException($"Email '{request.Email}' sudah digunakan");
        }

        if (!string.IsNullOrWhiteSpace(request.Nip))
        {
            var nipExists = await _context.Teachers.AnyAsync(x => x.Nip == request.Nip, ct);
            if (nipExists)
            {
                throw new ConflictException($"NIP '{request.Nip}' sudah ada");
            }
        }

        var user = new ApplicationUser
        {
            UserName = request.Username,
            Email = request.Email,
            FullName = request.FullName,
            Role = UserRole.Guru,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            throw new BadRequestException($"Gagal membuat user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        var teacher = new Teacher
        {
            UserId = user.Id,
            Nip = request.Nip,
            Nuptk = request.Nuptk,
            FullName = request.FullName,
            Gender = request.Gender,
            PlaceOfBirth = request.PlaceOfBirth,
            DateOfBirth = request.DateOfBirth,
            Address = request.Address,
            Phone = request.Phone,
            Email = request.Email,
            LastEducation = request.LastEducation,
            EmploymentStatus = request.EmploymentStatus
        };

        _context.Teachers.Add(teacher);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Guru {Name} berhasil dibuat dengan username {Username}", teacher.FullName, user.UserName);

        return (await GetByIdAsync(teacher.Id, ct))!;
    }

    public async Task<TeacherResponse> UpdateAsync(Guid id, UpdateTeacherRequest request, CancellationToken ct)
    {
        var teacher = await _context.Teachers
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (teacher is null)
        {
            throw new NotFoundException($"Guru dengan ID '{id}' tidak ditemukan");
        }

        if (!string.IsNullOrWhiteSpace(request.Nip))
        {
            var nipExists = await _context.Teachers.AnyAsync(x => x.Nip == request.Nip && x.Id != id, ct);
            if (nipExists)
            {
                throw new ConflictException($"NIP '{request.Nip}' sudah ada");
            }
        }

        teacher.Nip = request.Nip;
        teacher.Nuptk = request.Nuptk;
        teacher.FullName = request.FullName;
        teacher.Gender = request.Gender;
        teacher.PlaceOfBirth = request.PlaceOfBirth;
        teacher.DateOfBirth = request.DateOfBirth;
        teacher.Address = request.Address;
        teacher.Phone = request.Phone;
        teacher.Email = request.Email;
        teacher.LastEducation = request.LastEducation;
        teacher.EmploymentStatus = request.EmploymentStatus;

        teacher.User.FullName = request.FullName;
        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            teacher.User.Email = request.Email;
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Guru {Name} berhasil diupdate", teacher.FullName);

        return (await GetByIdAsync(teacher.Id, ct))!;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var teacher = await _context.Teachers
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (teacher is null)
        {
            throw new NotFoundException($"Guru dengan ID '{id}' tidak ditemukan");
        }

        _context.Teachers.Remove(teacher);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Guru {Name} berhasil dihapus", teacher.FullName);
    }

    public async Task AssignSubjectsAsync(AssignSubjectsRequest request, CancellationToken ct)
    {
        var teacher = await _context.Teachers.FindAsync([request.TeacherId], ct);
        if (teacher is null)
        {
            throw new NotFoundException($"Guru dengan ID '{request.TeacherId}' tidak ditemukan");
        }

        foreach (var subjectId in request.SubjectIds)
        {
            var subject = await _context.Subjects.FindAsync([subjectId], ct);
            if (subject is null)
            {
                throw new NotFoundException($"Mata pelajaran dengan ID '{subjectId}' tidak ditemukan");
            }
        }

        var existingAssignments = await _context.TeacherSubjects
            .Where(x => x.TeacherId == request.TeacherId)
            .ToListAsync(ct);

        _context.TeacherSubjects.RemoveRange(existingAssignments);

        var newAssignments = request.SubjectIds.Select(subjectId => new TeacherSubject
        {
            TeacherId = request.TeacherId,
            SubjectId = subjectId
        }).ToList();

        _context.TeacherSubjects.AddRange(newAssignments);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Mata pelajaran untuk guru {TeacherId} berhasil di-assign", request.TeacherId);
    }

    public async Task<List<Guid>> GetAssignedSubjectIdsAsync(Guid teacherId, CancellationToken ct)
    {
        return await _context.TeacherSubjects
            .Where(x => x.TeacherId == teacherId)
            .Select(x => x.SubjectId)
            .ToListAsync(ct);
    }
}
