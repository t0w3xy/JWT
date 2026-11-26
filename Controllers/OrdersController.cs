using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Auth;
using ShopApi.Dtos;
using ShopApi.Services;

namespace ShopApi.Controllers;

// /api/orders
//  все заказы, изменение статуса, удаление — только Admin;
//  свои заказы (/my), чтение и создание заказа — владелец или Admin.
[Authorize]
public class OrdersController : CrudController<OrderDto, CreateOrderDto, UpdateOrderDto, PatchOrderDto>
{
    private readonly IOrderService _orders;
    private readonly IAuthorizationService _authorization;

    public OrdersController(IOrderService service, IAuthorizationService authorization) : base(service)
    {
        _orders = service;
        _authorization = authorization;
    }

    private async Task<bool> CanAccessAsync(int ownerId) =>
        (await _authorization.AuthorizeAsync(User, new OwnedResource(ownerId), Policies.OwnerOrAdmin)).Succeeded;

    [Authorize(Policy = Policies.AdminOnly)]
    public override Task<ActionResult<List<OrderDto>>> GetAll(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default) =>
        base.GetAll(page, pageSize, cancellationToken);

    // GET /api/orders/my — заказы текущего пользователя
    [HttpGet("my")]
    public async Task<ActionResult<List<OrderDto>>> GetMy(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (userId is null) return Unauthorized();

        var (items, total) = await _orders.GetByUserAsync(userId.Value, page, pageSize, cancellationToken);
        Response.Headers["X-Total-Count"] = total.ToString();
        return Ok(items);
    }

    public override async Task<ActionResult<OrderDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var order = await _orders.GetByIdAsync(id, cancellationToken);
        if (order is null) return NotFound();

        if (!await CanAccessAsync(order.User.Id)) return Forbid();
        return Ok(order);
    }

    // Обычный пользователь может оформить заказ только на себя; Admin — на любого
    public override async Task<ActionResult<OrderDto>> Create(CreateOrderDto dto, CancellationToken cancellationToken)
    {
        if (!await CanAccessAsync(dto.UserId)) return Forbid();
        return await base.Create(dto, cancellationToken);
    }

    [Authorize(Policy = Policies.AdminOnly)]
    public override Task<ActionResult<OrderDto>> Update(int id, UpdateOrderDto dto, CancellationToken cancellationToken) =>
        base.Update(id, dto, cancellationToken);

    [Authorize(Policy = Policies.AdminOnly)]
    public override Task<ActionResult<OrderDto>> Patch(int id, PatchOrderDto dto, CancellationToken cancellationToken) =>
        base.Patch(id, dto, cancellationToken);

    [Authorize(Policy = Policies.AdminOnly)]
    public override Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        base.Delete(id, cancellationToken);
}
