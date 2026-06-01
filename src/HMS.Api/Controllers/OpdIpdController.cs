using HMS.Application.Common;
using HMS.Application.Contracts;
using HMS.Domain.Entities;
using HMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Doctor)},{nameof(UserRole.Nurse)},{nameof(UserRole.Receptionist)}")]
[Route("api/opd-visits")]
public sealed class OpdVisitsController : CrudController<OpdVisit, OpdVisitDto, CreateOpdVisitDto, UpdateOpdVisitDto>
{
    public OpdVisitsController(IGenericCrudService<OpdVisit, OpdVisitDto, CreateOpdVisitDto, UpdateOpdVisitDto> service) : base(service)
    {
    }
}

[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Doctor)},{nameof(UserRole.Nurse)},{nameof(UserRole.Receptionist)}")]
[Route("api/ipd-admissions")]
public sealed class IpdAdmissionsController : ControllerBase
{
    private readonly IInpatientService _service;

    public IpdAdmissionsController(IInpatientService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<InpatientAdmissionDto>>>> GetPaged([FromQuery] QueryParameters query, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<PagedResult<InpatientAdmissionDto>>.Ok(await _service.GetPagedAsync(query, cancellationToken)));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<InpatientAdmissionDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<InpatientAdmissionDto>.Ok(await _service.GetByIdAsync(id, cancellationToken)));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<InpatientAdmissionDto>>> Admit([FromBody] CreateInpatientAdmissionDto dto, CancellationToken cancellationToken)
    {
        var created = await _service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ApiResponse<InpatientAdmissionDto>.Ok(created, "Patient admitted successfully."));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<InpatientAdmissionDto>>> Update(Guid id, [FromBody] UpdateInpatientAdmissionDto dto, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<InpatientAdmissionDto>.Ok(await _service.UpdateAsync(id, dto, cancellationToken), "Admission updated successfully."));
    }

    [HttpPatch("{id:guid}/discharge")]
    public async Task<ActionResult<ApiResponse<InpatientAdmissionDto>>> Discharge(Guid id, [FromBody] DischargePatientDto dto, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<InpatientAdmissionDto>.Ok(await _service.DischargeAsync(id, dto.DischargeSummary, cancellationToken), "Patient discharged successfully."));
    }
}
