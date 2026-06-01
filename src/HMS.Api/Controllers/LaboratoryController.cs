using HMS.Application.Common;
using HMS.Application.Contracts;
using HMS.Domain.Entities;
using HMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[ApiController]
[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Doctor)},{nameof(UserRole.LabTechnician)}")]
[Route("api/laboratory")]
public sealed class LaboratoryController : ControllerBase
{
    private readonly IGenericCrudService<LabTest, LabTestDto, CreateLabTestDto, UpdateLabTestDto> _tests;
    private readonly IGenericCrudService<LabTestBooking, LabTestBookingDto, CreateLabTestBookingDto, UpdateLabTestBookingDto> _bookings;
    private readonly IGenericCrudService<LabReport, LabReportDto, CreateLabReportDto, UpdateLabReportDto> _reports;

    public LaboratoryController(
        IGenericCrudService<LabTest, LabTestDto, CreateLabTestDto, UpdateLabTestDto> tests,
        IGenericCrudService<LabTestBooking, LabTestBookingDto, CreateLabTestBookingDto, UpdateLabTestBookingDto> bookings,
        IGenericCrudService<LabReport, LabReportDto, CreateLabReportDto, UpdateLabReportDto> reports)
    {
        _tests = tests;
        _bookings = bookings;
        _reports = reports;
    }

    [HttpGet("tests")]
    public async Task<ActionResult<ApiResponse<PagedResult<LabTestDto>>>> GetTests([FromQuery] QueryParameters query, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<LabTestDto>>.Ok(await _tests.GetPagedAsync(query, cancellationToken)));

    [HttpPost("tests")]
    public async Task<ActionResult<ApiResponse<LabTestDto>>> CreateTest([FromBody] CreateLabTestDto dto, CancellationToken cancellationToken) =>
        Ok(ApiResponse<LabTestDto>.Ok(await _tests.CreateAsync(dto, cancellationToken), "Lab test created successfully."));

    [HttpGet("bookings")]
    public async Task<ActionResult<ApiResponse<PagedResult<LabTestBookingDto>>>> GetBookings([FromQuery] QueryParameters query, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<LabTestBookingDto>>.Ok(await _bookings.GetPagedAsync(query, cancellationToken)));

    [HttpPost("bookings")]
    public async Task<ActionResult<ApiResponse<LabTestBookingDto>>> BookTest([FromBody] CreateLabTestBookingDto dto, CancellationToken cancellationToken) =>
        Ok(ApiResponse<LabTestBookingDto>.Ok(await _bookings.CreateAsync(dto, cancellationToken), "Lab test booked successfully."));

    [HttpPut("bookings/{id:guid}")]
    public async Task<ActionResult<ApiResponse<LabTestBookingDto>>> UpdateBooking(Guid id, [FromBody] UpdateLabTestBookingDto dto, CancellationToken cancellationToken) =>
        Ok(ApiResponse<LabTestBookingDto>.Ok(await _bookings.UpdateAsync(id, dto, cancellationToken), "Lab booking updated successfully."));

    [HttpGet("reports")]
    public async Task<ActionResult<ApiResponse<PagedResult<LabReportDto>>>> GetReports([FromQuery] QueryParameters query, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<LabReportDto>>.Ok(await _reports.GetPagedAsync(query, cancellationToken)));

    [HttpPost("reports")]
    public async Task<ActionResult<ApiResponse<LabReportDto>>> UploadReport([FromBody] CreateLabReportDto dto, CancellationToken cancellationToken) =>
        Ok(ApiResponse<LabReportDto>.Ok(await _reports.CreateAsync(dto, cancellationToken), "Lab report uploaded successfully."));
}
