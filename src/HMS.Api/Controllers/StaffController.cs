using HMS.Application.Contracts;
using HMS.Domain.Entities;
using HMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[Authorize(Roles = nameof(UserRole.Admin))]
[Route("api/staff")]
public sealed class StaffController : CrudController<Staff, StaffDto, CreateStaffDto, UpdateStaffDto>
{
    public StaffController(IGenericCrudService<Staff, StaffDto, CreateStaffDto, UpdateStaffDto> service) : base(service)
    {
    }
}
