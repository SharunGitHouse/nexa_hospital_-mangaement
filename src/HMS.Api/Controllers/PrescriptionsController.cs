using HMS.Application.Contracts;
using HMS.Domain.Entities;
using HMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Doctor)},{nameof(UserRole.Pharmacist)}")]
[Route("api/prescriptions")]
public sealed class PrescriptionsController : CrudController<Prescription, PrescriptionDto, CreatePrescriptionDto, UpdatePrescriptionDto>
{
    public PrescriptionsController(IGenericCrudService<Prescription, PrescriptionDto, CreatePrescriptionDto, UpdatePrescriptionDto> service) : base(service)
    {
    }
}

[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Doctor)},{nameof(UserRole.Pharmacist)}")]
[Route("api/prescription-items")]
public sealed class PrescriptionItemsController : CrudController<PrescriptionItem, PrescriptionItemDto, CreatePrescriptionItemDto, UpdatePrescriptionItemDto>
{
    public PrescriptionItemsController(IGenericCrudService<PrescriptionItem, PrescriptionItemDto, CreatePrescriptionItemDto, UpdatePrescriptionItemDto> service) : base(service)
    {
    }
}
