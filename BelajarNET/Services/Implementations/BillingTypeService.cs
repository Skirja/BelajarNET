using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class BillingTypeService : IBillingTypeService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public BillingTypeService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<BillingTypeResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        var query = _context.BillingTypes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(bt => bt.Name.Contains(search));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(bt => bt.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var itemDtos = _mapper.Map<List<BillingTypeResponse>>(items);

        return new PagedResult<BillingTypeResponse>(
            itemDtos,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<BillingTypeResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var billingType = await _context.BillingTypes
            .FirstOrDefaultAsync(bt => bt.Id == id, ct);

        return billingType == null ? null : _mapper.Map<BillingTypeResponse>(billingType);
    }

    public async Task<BillingTypeResponse> CreateAsync(CreateBillingTypeRequest request, CancellationToken ct)
    {
        var exists = await _context.BillingTypes
            .AnyAsync(bt => bt.Name == request.Name, ct);

        if (exists)
            throw new ConflictException($"Billing type with name '{request.Name}' already exists");

        var billingType = new BillingType
        {
            Name = request.Name,
            IsRecurring = request.IsRecurring
        };

        _context.BillingTypes.Add(billingType);
        await _context.SaveChangesAsync(ct);

        return _mapper.Map<BillingTypeResponse>(billingType);
    }

    public async Task<BillingTypeResponse> UpdateAsync(Guid id, UpdateBillingTypeRequest request, CancellationToken ct)
    {
        var billingType = await _context.BillingTypes
            .FirstOrDefaultAsync(bt => bt.Id == id, ct);

        if (billingType == null)
            throw new NotFoundException($"Billing type with ID {id} not found");

        var exists = await _context.BillingTypes
            .AnyAsync(bt => bt.Name == request.Name && bt.Id != id, ct);

        if (exists)
            throw new ConflictException($"Billing type with name '{request.Name}' already exists");

        billingType.Name = request.Name;
        billingType.IsRecurring = request.IsRecurring;

        await _context.SaveChangesAsync(ct);

        return _mapper.Map<BillingTypeResponse>(billingType);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var billingType = await _context.BillingTypes
            .FirstOrDefaultAsync(bt => bt.Id == id, ct);

        if (billingType == null)
            throw new NotFoundException($"Billing type with ID {id} not found");

        var hasTemplates = await _context.BillingTemplates
            .AnyAsync(bt => bt.BillingTypeId == id, ct);

        if (hasTemplates)
            throw new ConflictException("Cannot delete billing type that has associated templates");

        billingType.IsDeleted = true;
        billingType.DeletedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
