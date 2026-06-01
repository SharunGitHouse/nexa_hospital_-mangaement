using HMS.Application.Common;
using HMS.Application.Contracts;
using HMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[ApiController]
[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Pharmacist)},{nameof(UserRole.Doctor)}")]
[Route("api/pharmacy")]
public sealed class PharmacyController : ControllerBase
{
    private readonly IPharmacyService _service;

    public PharmacyController(IPharmacyService service)
    {
        _service = service;
    }

    [HttpGet("medicines")]
    public async Task<ActionResult<ApiResponse<PagedResult<MedicineDto>>>> GetMedicines([FromQuery] QueryParameters query, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<PagedResult<MedicineDto>>.Ok(await _service.GetPagedAsync(query, cancellationToken)));
    }

    [HttpGet("medicines/{id:guid}")]
    public async Task<ActionResult<ApiResponse<MedicineDto>>> GetMedicine(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<MedicineDto>.Ok(await _service.GetByIdAsync(id, cancellationToken)));
    }

    [HttpPost("medicines")]
    public async Task<ActionResult<ApiResponse<MedicineDto>>> CreateMedicine([FromBody] CreateMedicineDto dto, CancellationToken cancellationToken)
    {
        var created = await _service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetMedicine), new { id = created.Id }, ApiResponse<MedicineDto>.Ok(created, "Medicine created successfully."));
    }

    [HttpPut("medicines/{id:guid}")]
    public async Task<ActionResult<ApiResponse<MedicineDto>>> UpdateMedicine(Guid id, [FromBody] UpdateMedicineDto dto, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<MedicineDto>.Ok(await _service.UpdateAsync(id, dto, cancellationToken), "Medicine updated successfully."));
    }

    [HttpDelete("medicines/{id:guid}")]
    public async Task<IActionResult> DeleteMedicine(Guid id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("medicine-issues")]
    public async Task<ActionResult<ApiResponse<MedicineIssueDto>>> IssueMedicine([FromBody] CreateMedicineIssueDto dto, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<MedicineIssueDto>.Ok(await _service.IssueMedicineAsync(dto, cancellationToken), "Medicine issued successfully."));
    }
}
