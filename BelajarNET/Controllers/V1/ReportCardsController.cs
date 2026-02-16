using BelajarNET.Models.DTOs.Grading;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/report-cards")]
[Authorize]
public class ReportCardsController : ControllerBase
{
    private readonly IReportCardService _service;

    public ReportCardsController(IReportCardService service)
    {
        _service = service;
    }

    [HttpGet("student/{studentId:guid}")]
    [ProducesResponseType(typeof(ReportCardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReportCardResponse>> GenerateReportCard(
        Guid studentId,
        [FromQuery] Guid semesterId,
        CancellationToken ct)
    {
        var result = await _service.GenerateReportCardAsync(studentId, semesterId, ct);
        return Ok(result);
    }

    [HttpGet("class/{classRoomId:guid}")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(List<ReportCardResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<ReportCardResponse>>> GenerateClassReportCards(
        Guid classRoomId,
        [FromQuery] Guid semesterId,
        CancellationToken ct)
    {
        var result = await _service.GenerateClassReportCardsAsync(classRoomId, semesterId, ct);
        return Ok(result);
    }
}
