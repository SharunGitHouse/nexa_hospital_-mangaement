using HMS.Application.Contracts;
using HMS.Domain.Entities;
using HMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Doctor)},{nameof(UserRole.Nurse)},{nameof(UserRole.Receptionist)}")]
[Route("api/patients")]
public sealed class PatientsController : CrudController<Patient, PatientDto, CreatePatientDto, UpdatePatientDto>
{
    public PatientsController(IGenericCrudService<Patient, PatientDto, CreatePatientDto, UpdatePatientDto> service) : base(service)
    {
    }
}
