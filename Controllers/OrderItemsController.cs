using Microsoft.AspNetCore.Authorization;
using ShopApi.Auth;
using ShopApi.Dtos;
using ShopApi.Services;

namespace ShopApi.Controllers;

// /api/orderitems
[Authorize(Policy = Policies.AdminOnly)]
public class OrderItemsController : CrudController<OrderItemDto, CreateOrderItemDto, UpdateOrderItemDto, PatchOrderItemDto>
{
    public OrderItemsController(IOrderItemService service) : base(service) { }
}
