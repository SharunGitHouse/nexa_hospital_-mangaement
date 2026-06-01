using HMS.Application.Common;
using HMS.Application.Contracts;
using HMS.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Api.Controllers;

[ApiController]
public abstract class CrudController<TEntity, TReadDto, TCreateDto, TUpdateDto> : ControllerBase
    where TEntity : AuditableEntity
{
    private readonly IGenericCrudService<TEntity, TReadDto, TCreateDto, TUpdateDto> _service;

    protected CrudController(IGenericCrudService<TEntity, TReadDto, TCreateDto, TUpdateDto> service)
    {
        _service = service;
    }

    [HttpGet]
    public virtual async Task<ActionResult<ApiResponse<PagedResult<TReadDto>>>> GetPaged([FromQuery] QueryParameters query, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<PagedResult<TReadDto>>.Ok(await _service.GetPagedAsync(query, cancellationToken)));
    }

    [HttpGet("{id:guid}")]
    public virtual async Task<ActionResult<ApiResponse<TReadDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<TReadDto>.Ok(await _service.GetByIdAsync(id, cancellationToken)));
    }

    [HttpPost]
    public virtual async Task<ActionResult<ApiResponse<TReadDto>>> Create([FromBody] TCreateDto dto, CancellationToken cancellationToken)
    {
        var created = await _service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = typeof(TReadDto).GetProperty("Id")?.GetValue(created) }, ApiResponse<TReadDto>.Ok(created, "Created successfully."));
    }

    [HttpPut("{id:guid}")]
    public virtual async Task<ActionResult<ApiResponse<TReadDto>>> Update(Guid id, [FromBody] TUpdateDto dto, CancellationToken cancellationToken)
    {
        return Ok(ApiResponse<TReadDto>.Ok(await _service.UpdateAsync(id, dto, cancellationToken), "Updated successfully."));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public virtual async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
