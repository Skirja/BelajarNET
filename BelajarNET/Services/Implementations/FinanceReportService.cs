using BelajarNET.Data;
using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace BelajarNET.Services.Implementations;

public class FinanceReportService : IFinanceReportService
{
    private readonly AppDbContext _context;

    public FinanceReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<MonthlyRevenueReportResponse> GetMonthlyReportAsync(int year, int month, CancellationToken ct)
    {
        var invoices = await _context.Invoices
            .Where(i => i.Year == year && i.Month == month)
            .ToListAsync(ct);

        var totalInvoiced = invoices.Sum(i => i.Amount);
        var totalPaid = invoices.Sum(i => i.PaidAmount);
        var totalOutstanding = invoices.Sum(i => i.Amount + i.LateFee - i.PaidAmount);
        var totalLateFee = invoices.Sum(i => i.LateFee);

        var paidCount = invoices.Count(i => i.Status == InvoiceStatus.Paid);
        var unpaidCount = invoices.Count(i => i.Status == InvoiceStatus.Unpaid);
        var overdueCount = invoices.Count(i => i.Status == InvoiceStatus.Overdue);

        var monthName = new DateTime(year, month, 1).ToString("MMMM", CultureInfo.InvariantCulture);

        return new MonthlyRevenueReportResponse
        {
            Year = year,
            Month = month,
            MonthName = monthName,
            TotalInvoiced = totalInvoiced,
            TotalPaid = totalPaid,
            TotalOutstanding = totalOutstanding,
            TotalLateFee = totalLateFee,
            InvoiceCount = invoices.Count,
            PaidInvoiceCount = paidCount,
            UnpaidInvoiceCount = unpaidCount,
            OverdueInvoiceCount = overdueCount
        };
    }

    public async Task<YearlyRevenueReportResponse> GetYearlyReportAsync(int year, CancellationToken ct)
    {
        var invoices = await _context.Invoices
            .Where(i => i.Year == year)
            .ToListAsync(ct);

        var totalInvoiced = invoices.Sum(i => i.Amount);
        var totalPaid = invoices.Sum(i => i.PaidAmount);
        var totalOutstanding = invoices.Sum(i => i.Amount + i.LateFee - i.PaidAmount);
        var totalLateFee = invoices.Sum(i => i.LateFee);

        var paidCount = invoices.Count(i => i.Status == InvoiceStatus.Paid);
        var unpaidCount = invoices.Count(i => i.Status == InvoiceStatus.Unpaid);
        var overdueCount = invoices.Count(i => i.Status == InvoiceStatus.Overdue);

        var monthlyBreakdown = new List<MonthlyRevenueReportResponse>();
        for (int month = 1; month <= 12; month++)
        {
            var monthInvoices = invoices.Where(i => i.Month == month).ToList();
            if (monthInvoices.Any())
            {
                var monthName = new DateTime(year, month, 1).ToString("MMMM", CultureInfo.InvariantCulture);
                monthlyBreakdown.Add(new MonthlyRevenueReportResponse
                {
                    Year = year,
                    Month = month,
                    MonthName = monthName,
                    TotalInvoiced = monthInvoices.Sum(i => i.Amount),
                    TotalPaid = monthInvoices.Sum(i => i.PaidAmount),
                    TotalOutstanding = monthInvoices.Sum(i => i.Amount + i.LateFee - i.PaidAmount),
                    TotalLateFee = monthInvoices.Sum(i => i.LateFee),
                    InvoiceCount = monthInvoices.Count,
                    PaidInvoiceCount = monthInvoices.Count(i => i.Status == InvoiceStatus.Paid),
                    UnpaidInvoiceCount = monthInvoices.Count(i => i.Status == InvoiceStatus.Unpaid),
                    OverdueInvoiceCount = monthInvoices.Count(i => i.Status == InvoiceStatus.Overdue)
                });
            }
        }

        return new YearlyRevenueReportResponse
        {
            Year = year,
            TotalInvoiced = totalInvoiced,
            TotalPaid = totalPaid,
            TotalOutstanding = totalOutstanding,
            TotalLateFee = totalLateFee,
            InvoiceCount = invoices.Count,
            PaidInvoiceCount = paidCount,
            UnpaidInvoiceCount = unpaidCount,
            OverdueInvoiceCount = overdueCount,
            MonthlyBreakdown = monthlyBreakdown
        };
    }

    public async Task<List<OutstandingInvoiceReportResponse>> GetOutstandingInvoicesReportAsync(Guid? classRoomId, CancellationToken ct)
    {
        var query = _context.Invoices
            .Include(i => i.Student)
            .Include(i => i.BillingType)
            .Include(i => i.AcademicYear)
            .Where(i => i.Status != InvoiceStatus.Paid);

        if (classRoomId.HasValue)
        {
            var studentIds = await _context.StudentClassRooms
                .Where(scr => scr.ClassRoomId == classRoomId.Value)
                .Select(scr => scr.StudentId)
                .Distinct()
                .ToListAsync(ct);

            query = query.Where(i => studentIds.Contains(i.StudentId));
        }

        var invoices = await query.ToListAsync(ct);

        var groupedByStudent = invoices.GroupBy(i => new
        {
            i.StudentId,
            i.Student.Nis,
            i.Student.FullName
        });

        var result = new List<OutstandingInvoiceReportResponse>();

        foreach (var group in groupedByStudent)
        {
            var studentInvoices = group.ToList();
            
            var className = await _context.StudentClassRooms
                .Include(scr => scr.ClassRoom)
                .Where(scr => scr.StudentId == group.Key.StudentId)
                .OrderByDescending(scr => scr.Id)
                .Select(scr => scr.ClassRoom.Name)
                .FirstOrDefaultAsync(ct) ?? "N/A";

            var invoiceResponses = studentInvoices.Select(i => new InvoiceResponse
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

            result.Add(new OutstandingInvoiceReportResponse
            {
                StudentNis = group.Key.Nis,
                StudentName = group.Key.FullName,
                ClassName = className,
                TotalOutstandingInvoices = studentInvoices.Count,
                TotalOutstandingAmount = studentInvoices.Sum(i => i.Amount + i.LateFee - i.PaidAmount),
                TotalLateFee = studentInvoices.Sum(i => i.LateFee),
                Invoices = invoiceResponses
            });
        }

        return result.OrderByDescending(r => r.TotalOutstandingAmount).ToList();
    }
}
