using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Grading;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/grades")]
[Authorize]
public class GradesController : ControllerBase
{
    private readonly IGradingService _gradingService;
    private readonly ISubjectKkmService _kkmService;

    public GradesController(IGradingService gradingService, ISubjectKkmService kkmService)
    {
        _gradingService = gradingService;
        _kkmService = kkmService;
    }

    // ===== Grades =====

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<GradeResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<GradeResponse>>> GetAll(
        [FromQuery] Guid? studentId,
        [FromQuery] Guid? subjectId,
        [FromQuery] Guid? gradeComponentId,
        [FromQuery] Guid? semesterId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _gradingService.GetAllAsync(
            studentId,
            subjectId,
            gradeComponentId,
            semesterId,
            page,
            pageSize,
            ct);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GradeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GradeResponse>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _gradingService.GetByIdAsync(id, ct);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost("batch")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(List<GradeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<GradeResponse>>> BatchCreateOrUpdate(
        [FromBody] BatchGradeRequest request,
        CancellationToken ct)
    {
        var result = await _gradingService.BatchCreateOrUpdateAsync(request, ct);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(GradeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GradeResponse>> Update(
        Guid id,
        [FromBody] UpdateGradeRequest request,
        CancellationToken ct)
    {
        var result = await _gradingService.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _gradingService.DeleteAsync(id, ct);
        return NoContent();
    }

    // ===== Spiritual & Social Grades =====

    [HttpGet("spiritual-social")]
    [ProducesResponseType(typeof(PagedResult<SpiritualSocialGradeResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<SpiritualSocialGradeResponse>>> GetSpiritualSocialGrades(
        [FromQuery] Guid? studentId,
        [FromQuery] Guid? semesterId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _gradingService.GetSpiritualSocialGradesAsync(studentId, semesterId, page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("spiritual-social/{id:guid}")]
    [ProducesResponseType(typeof(SpiritualSocialGradeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SpiritualSocialGradeResponse>> GetSpiritualSocialGradeById(
        Guid id,
        CancellationToken ct)
    {
        var result = await _gradingService.GetSpiritualSocialGradeByIdAsync(id, ct);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost("spiritual-social")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(SpiritualSocialGradeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SpiritualSocialGradeResponse>> CreateSpiritualSocialGrade(
        [FromBody] CreateSpiritualSocialGradeRequest request,
        CancellationToken ct)
    {
        var result = await _gradingService.CreateSpiritualSocialGradeAsync(request, ct);
        return CreatedAtAction(nameof(GetSpiritualSocialGradeById), new { id = result.Id }, result);
    }

    [HttpPut("spiritual-social/{id:guid}")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(SpiritualSocialGradeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SpiritualSocialGradeResponse>> UpdateSpiritualSocialGrade(
        Guid id,
        [FromBody] UpdateSpiritualSocialGradeRequest request,
        CancellationToken ct)
    {
        var result = await _gradingService.UpdateSpiritualSocialGradeAsync(id, request, ct);
        return Ok(result);
    }

    [HttpDelete("spiritual-social/{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSpiritualSocialGrade(Guid id, CancellationToken ct)
    {
        await _gradingService.DeleteSpiritualSocialGradeAsync(id, ct);
        return NoContent();
    }

    // ===== Subject KKM =====

    [HttpGet("kkm")]
    [ProducesResponseType(typeof(PagedResult<SubjectKkmResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<SubjectKkmResponse>>> GetKkms(
        [FromQuery] Guid? subjectId,
        [FromQuery] Guid? academicYearId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _kkmService.GetAllAsync(subjectId, academicYearId, page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("kkm/{id:guid}")]
    [ProducesResponseType(typeof(SubjectKkmResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubjectKkmResponse>> GetKkmById(Guid id, CancellationToken ct)
    {
        var result = await _kkmService.GetByIdAsync(id, ct);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost("kkm")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(SubjectKkmResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SubjectKkmResponse>> CreateKkm(
        [FromBody] CreateSubjectKkmRequest request,
        CancellationToken ct)
    {
        var result = await _kkmService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetKkmById), new { id = result.Id }, result);
    }

    [HttpPut("kkm/{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(SubjectKkmResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubjectKkmResponse>> UpdateKkm(
        Guid id,
        [FromBody] UpdateSubjectKkmRequest request,
        CancellationToken ct)
    {
        var result = await _kkmService.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    [HttpDelete("kkm/{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteKkm(Guid id, CancellationToken ct)
    {
        await _kkmService.DeleteAsync(id, ct);
        return NoContent();
    }
}
