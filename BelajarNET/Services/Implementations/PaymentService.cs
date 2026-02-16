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

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public PaymentService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<PaymentResponse>> GetAllAsync(
        int page, int pageSize, Guid? invoiceId, DateTimeOffset? fromDate, DateTimeOffset? toDate, CancellationToken ct)
    {
        var query = _context.Payments
            .Include(p => p.Invoice)
            .AsQueryable();

        if (invoiceId.HasValue)
            query = query.Where(p => p.InvoiceId == invoiceId.Value);

        if (fromDate.HasValue)
            query = query.Where(p => p.PaymentDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(p => p.PaymentDate <= toDate.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(p => p.PaymentDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var itemDtos = items.Select(p => new PaymentResponse
        {
            Id = p.Id,
            InvoiceId = p.InvoiceId,
            InvoiceNumber = p.Invoice.InvoiceNumber,
            Amount = p.Amount,
            PaymentMethod = p.PaymentMethod,
            PaymentDate = p.PaymentDate,
            Notes = p.Notes,
            ReceivedBy = p.ReceivedBy,
            ExternalTransactionId = p.ExternalTransactionId,
            CreatedAt = p.CreatedAt
        }).ToList();

        return new PagedResult<PaymentResponse>(
            itemDtos,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<PaymentResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var payment = await _context.Payments
            .Include(p => p.Invoice)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        if (payment == null)
            return null;

        return new PaymentResponse
        {
            Id = payment.Id,
            InvoiceId = payment.InvoiceId,
            InvoiceNumber = payment.Invoice.InvoiceNumber,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            PaymentDate = payment.PaymentDate,
            Notes = payment.Notes,
            ReceivedBy = payment.ReceivedBy,
            ExternalTransactionId = payment.ExternalTransactionId,
            CreatedAt = payment.CreatedAt
        };
    }

    public async Task<PaymentResponse> CreateAsync(CreatePaymentRequest request, CancellationToken ct)
    {
        var invoice = await _context.Invoices
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, ct);

        if (invoice == null)
            throw new NotFoundException($"Invoice with ID {request.InvoiceId} not found");

        if (invoice.Status == InvoiceStatus.Paid)
            throw new BadRequestException("Invoice is already fully paid");

        var totalAmount = invoice.Amount + invoice.LateFee;
        var remainingAmount = totalAmount - invoice.PaidAmount;

        if (request.Amount > remainingAmount)
            throw new BadRequestException($"Payment amount ({request.Amount}) exceeds remaining balance ({remainingAmount})");

        var payment = new Payment
        {
            InvoiceId = request.InvoiceId,
            Amount = request.Amount,
            PaymentMethod = request.PaymentMethod,
            PaymentDate = request.PaymentDate ?? DateTimeOffset.UtcNow,
            Notes = request.Notes,
            ReceivedBy = request.ReceivedBy
        };

        _context.Payments.Add(payment);

        invoice.PaidAmount += request.Amount;

        if (invoice.PaidAmount >= totalAmount)
        {
            invoice.Status = InvoiceStatus.Paid;
        }
        else if (invoice.PaidAmount > 0)
        {
            invoice.Status = InvoiceStatus.PartiallyPaid;
        }

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(payment.Id, ct))!;
    }
}
