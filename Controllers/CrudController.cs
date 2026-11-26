using Microsoft.AspNetCore.Mvc;
using ShopApi.Dtos;
using ShopApi.Services;

namespace ShopApi.Controllers;

/// <summary>
/// Тонкий базовый контроллер: вызывает сервис и переводит результат в HTTP-статус.
///   null / false        → 404
///   InvalidOperationException (нарушено бизнес-правило) → 400
/// Никакой бизнес-логики и никакого доступа к данным здесь нет.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class CrudController<TDto, TCreate, TUpdate, TPatch> : ControllerBase
    where TDto : class, IHasId
{
    private readonly ICrudService<TDto, TCreate, TUpdate, TPatch> _service;

    protected CrudController(ICrudService<TDto, TCreate, TUpdate, TPatch> service)
    {
        _service = service;
    }

    // GET /api/{controller}?page=1&pageSize=10
    [HttpGet]
    public virtual async Task<ActionResult<List<TDto>>> GetAll(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var (items, total) = await _service.GetAllAsync(page, pageSize, cancellationToken);

        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items);
    }

    // GET /api/{controller}/5
    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var dto = await _service.GetByIdAsync(id, cancellationToken);
        if (dto is null) return NotFound();
        return Ok(dto);
    }

    // POST /api/{controller}
    [HttpPost]
    public virtual async Task<ActionResult<TDto>> Create(TCreate dto, CancellationToken cancellationToken)
    {
        try
        {
            var created = await _service.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // PUT /api/{controller}/5
    [HttpPut("{id:int}")]
    public virtual async Task<ActionResult<TDto>> Update(int id, TUpdate dto, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto, cancellationToken);
            if (updated is null) return NotFound();
            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // PATCH /api/{controller}/5
    [HttpPatch("{id:int}")]
    public virtual async Task<ActionResult<TDto>> Patch(int id, TPatch dto, CancellationToken cancellationToken)
    {
        try
        {
            var patched = await _service.PatchAsync(id, dto, cancellationToken);
            if (patched is null) return NotFound();
            return Ok(patched);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // DELETE /api/{controller}/5
    [HttpDelete("{id:int}")]
    public virtual async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id, cancellationToken);
            if (!deleted) return NotFound();
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
