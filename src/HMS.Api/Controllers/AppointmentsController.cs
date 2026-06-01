using HMS.Application.Common;
using HMS.Application.Contracts;
using HMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Doctor)},{nameof(UserRole.Nurse)},{nameof(UserRole.Receptionist)},{nameof(UserRole.Patient)}")]
[Route("api/appointments")]
public sealed class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;

    public AppointmentsController(IAppointmentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<AppointmentDto>>>> GetPaged([FromQuery] QueryParameters query, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<PagedResult<AppointmentDto>>.Ok(await _service.GetPagedAsync(query, cancellationToken)));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<AppointmentDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AppointmentDto>.Ok(await _service.GetByIdAsync(id, cancellationToken)));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<AppointmentDto>>> Create([FromBody] CreateAppointmentDto dto, CancellationToken cancellationToken)
    {
        var created = await _service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ApiResponse<AppointmentDto>.Ok(created, "Appointment booked successfully."));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<AppointmentDto>>> Update(Guid id, [FromBody] UpdateAppointmentDto dto, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AppointmentDto>.Ok(await _service.UpdateAsync(id, dto, cancellationToken), "Appointment updated successfully."));
    }

    [HttpPatch("{id:guid}/cancel")]
    public async Task<ActionResult<ApiResponse<AppointmentDto>>> Cancel(Guid id, [FromBody] CancelAppointmentDto dto, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AppointmentDto>.Ok(await _service.CancelAsync(id, dto.Reason, cancellationToken), "Appointment cancelled successfully."));
    }

    [HttpPatch("{id:guid}/reschedule")]
    public async Task<ActionResult<ApiResponse<AppointmentDto>>> Reschedule(Guid id, [FromBody] RescheduleAppointmentDto dto, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<AppointmentDto>.Ok(await _service.RescheduleAsync(id, dto.AppointmentAt, cancellationToken), "Appointment rescheduled successfully."));
    }
}
