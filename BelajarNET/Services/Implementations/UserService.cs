using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.User;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BelajarNET.Services.Implementations;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;

    public UserService(
        UserManager<ApplicationUser> userManager,
        AppDbContext context,
        IMapper mapper,
        ILogger<UserService> logger)
    {
        _userManager = userManager;
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<UserResponse>> GetAllAsync(
        int page, 
        int pageSize, 
        string? search, 
        CancellationToken ct = default)
    {
        var query = _userManager.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(u => 
                u.UserName!.ToLower().Contains(searchLower) ||
                u.Email!.ToLower().Contains(searchLower) ||
                u.FullName.ToLower().Contains(searchLower));
        }

        query = query.OrderByDescending(u => u.CreatedAt);

        var result = await PaginationHelper.CreatePagedResultAsync(
            query,
            page,
            pageSize,
            ct);

        var userResponses = _mapper.Map<List<UserResponse>>(result.Items);

        return new PagedResult<UserResponse>(
            userResponses,
            result.TotalCount,
            result.Page,
            result.PageSize,
            result.TotalPages);
    }

    public async Task<UserResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        
        if (user == null)
        {
            throw new NotFoundException("User", id.ToString());
        }

        return _mapper.Map<UserResponse>(user);
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var existingUser = await _userManager.FindByNameAsync(request.Username);
        if (existingUser != null)
        {
            throw new ConflictException($"Username '{request.Username}' sudah digunakan");
        }

        var existingEmail = await _userManager.FindByEmailAsync(request.Email);
        if (existingEmail != null)
        {
            throw new ConflictException($"Email '{request.Email}' sudah digunakan");
        }

        var user = new ApplicationUser
        {
            UserName = request.Username,
            Email = request.Email,
            FullName = request.FullName,
            Role = request.Role,
            PhoneNumber = request.PhoneNumber,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            _logger.LogError("Failed to create user {Username}: {Errors}", request.Username, errors);
            throw new BadRequestException($"Gagal membuat user: {errors}");
        }

        _logger.LogInformation("User {Username} created successfully with role {Role}", user.UserName, user.Role);

        return _mapper.Map<UserResponse>(user);
    }

    public async Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        
        if (user == null)
        {
            throw new NotFoundException("User", id.ToString());
        }

        if (user.Email != request.Email)
        {
            var existingEmail = await _userManager.FindByEmailAsync(request.Email);
            if (existingEmail != null && existingEmail.Id != id)
            {
                throw new ConflictException($"Email '{request.Email}' sudah digunakan");
            }
        }

        user.Email = request.Email;
        user.FullName = request.FullName;
        user.Role = request.Role;
        user.PhoneNumber = request.PhoneNumber;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            _logger.LogError("Failed to update user {UserId}: {Errors}", id, errors);
            throw new BadRequestException($"Gagal mengupdate user: {errors}");
        }

        _logger.LogInformation("User {UserId} updated successfully", id);

        return _mapper.Map<UserResponse>(user);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        
        if (user == null)
        {
            throw new NotFoundException("User", id.ToString());
        }

        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            _logger.LogError("Failed to delete user {UserId}: {Errors}", id, errors);
            throw new BadRequestException($"Gagal menghapus user: {errors}");
        }

        _logger.LogInformation("User {UserId} deleted successfully", id);
    }

    public async Task<UserResponse> ToggleActiveAsync(Guid id, bool isActive, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        
        if (user == null)
        {
            throw new NotFoundException("User", id.ToString());
        }

        user.IsActive = isActive;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            _logger.LogError("Failed to toggle active status for user {UserId}: {Errors}", id, errors);
            throw new BadRequestException($"Gagal mengubah status user: {errors}");
        }

        _logger.LogInformation("User {UserId} active status set to {IsActive}", id, isActive);

        return _mapper.Map<UserResponse>(user);
    }

    public async Task<UserResponse> GetCurrentUserAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        
        if (user == null)
        {
            throw new NotFoundException("User", userId.ToString());
        }

        return _mapper.Map<UserResponse>(user);
    }
}
