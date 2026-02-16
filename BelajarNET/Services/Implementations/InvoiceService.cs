using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class InvoiceService : IInvoiceService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public InvoiceService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<InvoiceResponse>> GetAllAsync(
        int page, int pageSize, Guid? studentId, Guid? billingTypeId, InvoiceStatus? status, int? month, int? year, CancellationToken ct)
    {
        var query = _context.Invoices
            .Include(i => i.Student)
            .Include(i => i.BillingType)
            .Include(i => i.AcademicYear)
            .AsQueryable();

        if (studentId.HasValue)
            query = query.Where(i => i.StudentId == studentId.Value);

        if (billingTypeId.HasValue)
            query = query.Where(i => i.BillingTypeId == billingTypeId.Value);

        if (status.HasValue)
            query = query.Where(i => i.Status == status.Value);

        if (month.HasValue)
            query = query.Where(i => i.Month == month.Value);

        if (year.HasValue)
            query = query.Where(i => i.Year == year.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(i => i.Year)
            .ThenByDescending(i => i.Month)
            .ThenBy(i => i.DueDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var itemDtos = items.Select(i => new InvoiceResponse
        {
            Id = i.Id,
            InvoiceNumber = i.InvoiceNumber,
            StudentId = i.StudentId,
            StudentName = i.Student.FullName,
            StudentNis = i.Student.Nis,
            BillingTypeId = i.BillingTypeId,
            BillingTypeName = i.BillingType.Name,
            AcademicYearId = i.AcademicYearId,
            AcademicYearName = i.AcademicYear.Name,
            Month = i.Month,
            Year = i.Year,
            Amount = i.Amount,
            PaidAmount = i.PaidAmount,
            RemainingAmount = i.Amount + i.LateFee - i.PaidAmount,
            LateFee = i.LateFee,
            DueDate = i.DueDate,
            Status = i.Status,
            CreatedAt = i.CreatedAt
        }).ToList();

        return new PagedResult<InvoiceResponse>(
            itemDtos,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<InvoiceDetailResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Student)
            .Include(i => i.BillingType)
            .Include(i => i.AcademicYear)
            .Include(i => i.Payments)
            .FirstOrDefaultAsync(i => i.Id == id, ct);

        if (invoice == null)
            return null;

        return new InvoiceDetailResponse
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            StudentId = invoice.StudentId,
            StudentName = invoice.Student.FullName,
            StudentNis = invoice.Student.Nis,
            BillingTypeId = invoice.BillingTypeId,
            BillingTypeName = invoice.BillingType.Name,
            AcademicYearId = invoice.AcademicYearId,
            AcademicYearName = invoice.AcademicYear.Name,
            Month = invoice.Month,
            Year = invoice.Year,
            Amount = invoice.Amount,
            PaidAmount = invoice.PaidAmount,
            RemainingAmount = invoice.Amount + invoice.LateFee - invoice.PaidAmount,
            LateFee = invoice.LateFee,
            DueDate = invoice.DueDate,
            Status = invoice.Status,
            CreatedAt = invoice.CreatedAt,
            Payments = invoice.Payments.Select(p => new PaymentResponse
            {
                Id = p.Id,
                InvoiceId = p.InvoiceId,
                InvoiceNumber = invoice.InvoiceNumber,
                Amount = p.Amount,
                PaymentMethod = p.PaymentMethod,
                PaymentDate = p.PaymentDate,
                Notes = p.Notes,
                ReceivedBy = p.ReceivedBy,
                ExternalTransactionId = p.ExternalTransactionId,
                CreatedAt = p.CreatedAt
            }).ToList()
        };
    }

    public async Task<InvoiceResponse> CreateAsync(CreateInvoiceRequest request, CancellationToken ct)
    {
        var studentExists = await _context.Students.AnyAsync(s => s.Id == request.StudentId, ct);
        if (!studentExists)
            throw new NotFoundException($"Student with ID {request.StudentId} not found");

        var billingTypeExists = await _context.BillingTypes.AnyAsync(bt => bt.Id == request.BillingTypeId, ct);
        if (!billingTypeExists)
            throw new NotFoundException($"Billing type with ID {request.BillingTypeId} not found");

        var academicYearExists = await _context.AcademicYears.AnyAsync(ay => ay.Id == request.AcademicYearId, ct);
        if (!academicYearExists)
            throw new NotFoundException($"Academic year with ID {request.AcademicYearId} not found");

        var invoiceNumber = await GenerateInvoiceNumberAsync(request.Year, request.Month, ct);

        var invoice = new Invoice
        {
            InvoiceNumber = invoiceNumber,
            StudentId = request.StudentId,
            BillingTypeId = request.BillingTypeId,
            AcademicYearId = request.AcademicYearId,
            Month = request.Month,
            Year = request.Year,
            Amount = request.Amount,
            PaidAmount = 0,
            LateFee = 0,
            DueDate = request.DueDate,
            Status = InvoiceStatus.Unpaid
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync(ct);

        var detail = await GetByIdAsync(invoice.Id, ct);
        if (detail == null)
            throw new NotFoundException($"Invoice with ID {invoice.Id} not found");

        return new InvoiceResponse
        {
            Id = detail.Id,
            InvoiceNumber = detail.InvoiceNumber,
            StudentId = detail.StudentId,
            StudentName = detail.StudentName,
            StudentNis = detail.StudentNis,
            BillingTypeId = detail.BillingTypeId,
            BillingTypeName = detail.BillingTypeName,
            AcademicYearId = detail.AcademicYearId,
            AcademicYearName = detail.AcademicYearName,
            Month = detail.Month,
            Year = detail.Year,
            Amount = detail.Amount,
            PaidAmount = detail.PaidAmount,
            RemainingAmount = detail.RemainingAmount,
            LateFee = detail.LateFee,
            DueDate = detail.DueDate,
            Status = detail.Status,
            CreatedAt = detail.CreatedAt
        };
    }

    public async Task GenerateMonthlyInvoicesAsync(CancellationToken ct)
    {
        var activeAcademicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(ay => ay.IsActive, ct);

        if (activeAcademicYear == null)
            return;

        var recurringTemplates = await _context.BillingTemplates
            .Include(bt => bt.BillingType)
            .Where(bt => bt.AcademicYearId == activeAcademicYear.Id && bt.BillingType.IsRecurring)
            .ToListAsync(ct);

        if (!recurringTemplates.Any())
            return;

        var now = DateTimeOffset.UtcNow;
        var currentMonth = now.Month;
        var currentYear = now.Year;

        var activeStudents = await _context.Students
            .Where(s => s.Status == StudentStatus.Active)
            .ToListAsync(ct);

        foreach (var template in recurringTemplates)
        {
            var studentsForTemplate = activeStudents.AsQueryable();

            if (template.GradeLevel.HasValue)
            {
                var studentIdsInGrade = await _context.StudentClassRooms
                    .Include(scr => scr.ClassRoom)
                    .Where(scr => scr.ClassRoom.GradeLevel == template.GradeLevel.Value
                        && scr.ClassRoom.AcademicYearId == activeAcademicYear.Id)
                    .Select(scr => scr.StudentId)
                    .Distinct()
                    .ToListAsync(ct);

                studentsForTemplate = activeStudents.Where(s => studentIdsInGrade.Contains(s.Id)).AsQueryable();
            }

            foreach (var student in studentsForTemplate)
            {
                var existingInvoice = await _context.Invoices
                    .AnyAsync(i => i.StudentId == student.Id
                        && i.BillingTypeId == template.BillingTypeId
                        && i.Month == currentMonth
                        && i.Year == currentYear, ct);

                if (existingInvoice)
                    continue;

                var studentOverride = await _context.StudentBillingOverrides
                    .FirstOrDefaultAsync(sbo => sbo.StudentId == student.Id
                        && sbo.BillingTemplateId == template.Id, ct);

                var amount = studentOverride?.CustomAmount ?? template.Amount;

                var dueDay = template.DueDay ?? 10;
                var dueDate = new DateOnly(currentYear, currentMonth, Math.Min(dueDay, DateTime.DaysInMonth(currentYear, currentMonth)));

                var invoiceNumber = await GenerateInvoiceNumberAsync(currentYear, currentMonth, ct);

                var invoice = new Invoice
                {
                    InvoiceNumber = invoiceNumber,
                    StudentId = student.Id,
                    BillingTypeId = template.BillingTypeId,
                    AcademicYearId = activeAcademicYear.Id,
                    Month = currentMonth,
                    Year = currentYear,
                    Amount = amount,
                    PaidAmount = 0,
                    LateFee = 0,
                    DueDate = dueDate,
                    Status = InvoiceStatus.Unpaid
                };

                _context.Invoices.Add(invoice);
            }
        }

        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateOverdueInvoicesAsync(CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var overdueInvoices = await _context.Invoices
            .Where(i => i.DueDate < today && i.Status != InvoiceStatus.Paid)
            .ToListAsync(ct);

        if (!overdueInvoices.Any())
            return;

        var academicYearIds = overdueInvoices.Select(i => i.AcademicYearId).Distinct().ToList();
        var lateFeeConfigs = await _context.LateFeeConfigs
            .Where(lfc => academicYearIds.Contains(lfc.AcademicYearId) && lfc.IsEnabled)
            .ToListAsync(ct);

        foreach (var invoice in overdueInvoices)
        {
            invoice.Status = InvoiceStatus.Overdue;

            var config = lateFeeConfigs.FirstOrDefault(lfc => lfc.AcademicYearId == invoice.AcademicYearId);
            if (config != null && config.IsEnabled)
            {
                var daysLate = today.DayNumber - invoice.DueDate.DayNumber;

                if (config.FeeType == LateFeeType.FixedPerDay)
                {
                    var lateFee = daysLate * config.Amount;
                    if (config.MaxFee.HasValue)
                        lateFee = Math.Min(lateFee, config.MaxFee.Value);

                    invoice.LateFee = lateFee;
                }
                else if (config.FeeType == LateFeeType.Percentage && invoice.LateFee == 0)
                {
                    var lateFee = invoice.Amount * (config.Amount / 100);
                    if (config.MaxFee.HasValue)
                        lateFee = Math.Min(lateFee, config.MaxFee.Value);

                    invoice.LateFee = lateFee;
                }
            }
        }

        await _context.SaveChangesAsync(ct);
    }

    public async Task<List<InvoiceResponse>> GetStudentInvoicesAsync(Guid studentId, Guid? academicYearId, CancellationToken ct)
    {
        var query = _context.Invoices
            .Include(i => i.Student)
            .Include(i => i.BillingType)
            .Include(i => i.AcademicYear)
            .Where(i => i.StudentId == studentId);

        if (academicYearId.HasValue)
            query = query.Where(i => i.AcademicYearId == academicYearId.Value);

        var invoices = await query
            .OrderByDescending(i => i.Year)
            .ThenByDescending(i => i.Month)
            .ToListAsync(ct);

        return invoices.Select(i => new InvoiceResponse
        {
            Id = i.Id,
            InvoiceNumber = i.InvoiceNumber,
            StudentId = i.StudentId,
            StudentName = i.Student.FullName,
            StudentNis = i.Student.Nis,
            BillingTypeId = i.BillingTypeId,
            BillingTypeName = i.BillingType.Name,
            AcademicYearId = i.AcademicYearId,
            AcademicYearName = i.AcademicYear.Name,
            Month = i.Month,
            Year = i.Year,
            Amount = i.Amount,
            PaidAmount = i.PaidAmount,
            RemainingAmount = i.Amount + i.LateFee - i.PaidAmount,
            LateFee = i.LateFee,
            DueDate = i.DueDate,
            Status = i.Status,
            CreatedAt = i.CreatedAt
        }).ToList();
    }

    private async Task<string> GenerateInvoiceNumberAsync(int year, int? month, CancellationToken ct)
    {
        var prefix = month.HasValue ? $"INV/{year:D4}/{month:D2}" : $"INV/{year:D4}";
        
        var lastInvoice = await _context.Invoices
            .Where(i => i.InvoiceNumber.StartsWith(prefix))
            .OrderByDescending(i => i.InvoiceNumber)
            .FirstOrDefaultAsync(ct);

        int sequence = 1;
        if (lastInvoice != null)
        {
            var lastNumberPart = lastInvoice.InvoiceNumber.Split('/').Last();
            if (int.TryParse(lastNumberPart, out var lastSeq))
                sequence = lastSeq + 1;
        }

        return $"{prefix}/{sequence:D4}";
    }
}
