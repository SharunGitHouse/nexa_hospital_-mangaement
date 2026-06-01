using HMS.Application.Contracts;
using HMS.Domain.Entities;
using HMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Receptionist)}")]
[Route("api/doctors")]
public sealed class DoctorsController : CrudController<Doctor, DoctorDto, CreateDoctorDto, UpdateDoctorDto>
{
    public DoctorsController(IGenericCrudService<Doctor, DoctorDto, CreateDoctorDto, UpdateDoctorDto> service) : base(service)
    {
    }
}

[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Doctor)},{nameof(UserRole.Receptionist)}")]
[Route("api/doctors/availability")]
public sealed class DoctorAvailabilityController : CrudController<DoctorAvailability, DoctorAvailabilityDto, CreateDoctorAvailabilityDto, UpdateDoctorAvailabilityDto>
{
    public DoctorAvailabilityController(IGenericCrudService<DoctorAvailability, DoctorAvailabilityDto, CreateDoctorAvailabilityDto, UpdateDoctorAvailabilityDto> service) : base(service)
    {
    }
}
