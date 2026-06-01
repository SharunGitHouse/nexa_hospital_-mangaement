using HMS.Application.Common;
using HMS.Application.Contracts;
using HMS.Domain.Entities;
using HMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[ApiController]
[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Receptionist)},{nameof(UserRole.Pharmacist)}")]
[Route("api/billing")]
public sealed class BillingController : ControllerBase
{
    private readonly IBillingService _billingService;
    private readonly IGenericCrudService<BillItem, BillItemDto, CreateBillItemDto, UpdateBillItemDto> _billItems;

    public BillingController(IBillingService billingService, IGenericCrudService<BillItem, BillItemDto, CreateBillItemDto, UpdateBillItemDto> billItems)
    {
        _billingService = billingService;
        _billItems = billItems;
    }

    [HttpGet("bills")]
    public async Task<ActionResult<ApiResponse<PagedResult<BillDto>>>> GetBills([FromQuery] QueryParameters query, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<BillDto>>.Ok(await _billingService.GetPagedAsync(query, cancellationToken)));

    [HttpGet("bills/{id:guid}")]
    public async Task<ActionResult<ApiResponse<BillDto>>> GetBill(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse<BillDto>.Ok(await _billingService.GetByIdAsync(id, cancellationToken)));

    [HttpPost("bills")]
    public async Task<ActionResult<ApiResponse<BillDto>>> CreateBill([FromBody] CreateBillDto dto, CancellationToken cancellationToken)
    {
        var created = await _billingService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetBill), new { id = created.Id }, ApiResponse<BillDto>.Ok(created, "Invoice generated successfully."));
    }

    [HttpPut("bills/{id:guid}")]
    public async Task<ActionResult<ApiResponse<BillDto>>> UpdateBill(Guid id, [FromBody] UpdateBillDto dto, CancellationToken cancellationToken) =>
        Ok(ApiResponse<BillDto>.Ok(await _billingService.UpdateAsync(id, dto, cancellationToken), "Invoice updated successfully."));

    [HttpPost("bills/{id:guid}/payments")]
    public async Task<ActionResult<ApiResponse<PaymentDto>>> AddPayment(Guid id, [FromBody] CreatePaymentDto dto, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PaymentDto>.Ok(await _billingService.AddPaymentAsync(id, dto, cancellationToken), "Payment captured successfully."));

    [HttpGet("bill-items")]
    public async Task<ActionResult<ApiResponse<PagedResult<BillItemDto>>>> GetBillItems([FromQuery] QueryParameters query, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<BillItemDto>>.Ok(await _billItems.GetPagedAsync(query, cancellationToken)));
}
