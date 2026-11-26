using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Auth;
using ShopApi.Dtos;
using ShopApi.Services;

namespace ShopApi.Controllers;

// Резервы: список — Admin; чтение, создание и отмена — владелец брони или Admin.
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _service;
    private readonly IAuthorizationService _authorization;

    public ReservationsController(IReservationService service, IAuthorizationService authorization)
    {
        _service = service;
        _authorization = authorization;
    }

    private async Task<bool> CanAccessAsync(int ownerId) =>
        (await _authorization.AuthorizeAsync(User, new OwnedResource(ownerId), Policies.OwnerOrAdmin)).Succeeded;

    // GET /api/reservations?page=1&pageSize=10
    [HttpGet]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<ActionResult<List<ReservationDto>>> GetAll(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var (items, total) = await _service.GetAllAsync(page, pageSize, cancellationToken);

        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items);
    }

    // GET /api/reservations/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservationDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var reservation = await _service.GetByIdAsync(id, cancellationToken);
        if (reservation is null) return NotFound();

        if (!await CanAccessAsync(reservation.User.Id)) return Forbid();
        return Ok(reservation);
    }

    // POST /api/reservations — зарезервировать товар (только на себя; Admin — на любого)
    [HttpPost]
    public async Task<ActionResult<ReservationDto>> Reserve(
        CreateReservationDto dto, CancellationToken cancellationToken)
    {
        if (!await CanAccessAsync(dto.UserId)) return Forbid();

        try
        {
            var reservation = await _service.ReserveAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST /api/reservations/5/release — отменить резерв (свой; Admin — любой)
    [HttpPost("{id:int}/release")]
    public async Task<ActionResult<ReservationDto>> Release(int id, CancellationToken cancellationToken)
    {
        var existing = await _service.GetByIdAsync(id, cancellationToken);
        if (existing is null) return NotFound();

        if (!await CanAccessAsync(existing.User.Id)) return Forbid();

        try
        {
            var reservation = await _service.ReleaseAsync(id, cancellationToken);
            if (reservation is null) return NotFound(); // уже снята
            return Ok(reservation);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
