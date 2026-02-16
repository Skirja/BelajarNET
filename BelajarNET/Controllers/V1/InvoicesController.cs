using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/invoices")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoicesController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<InvoiceResponse>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? studentId = null,
        [FromQuery] Guid? billingTypeId = null,
        [FromQuery] InvoiceStatus? status = null,
        [FromQuery] int? month = null,
        [FromQuery] int? year = null,
        CancellationToken ct = default)
    {
        var result = await _invoiceService.GetAllAsync(page, pageSize, studentId, billingTypeId, status, month, year, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<InvoiceDetailResponse>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _invoiceService.GetByIdAsync(id, ct);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<InvoiceResponse>> Create(
        [FromBody] CreateInvoiceRequest request,
        CancellationToken ct)
    {
        var result = await _invoiceService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("generate-monthly")]
    public async Task<ActionResult> GenerateMonthly(CancellationToken ct)
    {
        await _invoiceService.GenerateMonthlyInvoicesAsync(ct);
        return Ok(new { message = "Monthly invoices generated successfully" });
    }

    [HttpGet("student/{studentId:guid}")]
    public async Task<ActionResult<List<InvoiceResponse>>> GetStudentInvoices(
        Guid studentId,
        [FromQuery] Guid? academicYearId = null,
        CancellationToken ct = default)
    {
        var result = await _invoiceService.GetStudentInvoicesAsync(studentId, academicYearId, ct);
        return Ok(result);
    }
}
