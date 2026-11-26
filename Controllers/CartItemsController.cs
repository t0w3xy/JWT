using Microsoft.AspNetCore.Authorization;
using ShopApi.Auth;
using ShopApi.Dtos;
using ShopApi.Services;

namespace ShopApi.Controllers;

// /api/cartitems
[Authorize(Policy = Policies.AdminOnly)]
public class CartItemsController : CrudController<CartItemDto, CreateCartItemDto, UpdateCartItemDto, PatchCartItemDto>
{
    public CartItemsController(ICartItemService service) : base(service) { }
}
