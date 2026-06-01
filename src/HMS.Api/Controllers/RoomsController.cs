using HMS.Application.Contracts;
using HMS.Domain.Entities;
using HMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Nurse)},{nameof(UserRole.Receptionist)}")]
[Route("api/rooms")]
public sealed class RoomsController : CrudController<Room, RoomDto, CreateRoomDto, UpdateRoomDto>
{
    public RoomsController(IGenericCrudService<Room, RoomDto, CreateRoomDto, UpdateRoomDto> service) : base(service)
    {
    }
}

[Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Nurse)},{nameof(UserRole.Receptionist)}")]
[Route("api/beds")]
public sealed class BedsController : CrudController<Bed, BedDto, CreateBedDto, UpdateBedDto>
{
    public BedsController(IGenericCrudService<Bed, BedDto, CreateBedDto, UpdateBedDto> service) : base(service)
    {
    }
}
