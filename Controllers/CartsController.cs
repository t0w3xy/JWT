using Microsoft.AspNetCore.Authorization;
using ShopApi.Auth;
using ShopApi.Dtos;
using ShopApi.Services;

namespace ShopApi.Controllers;

// /api/carts
[Authorize(Policy = Policies.AdminOnly)]
public class CartsController : CrudController<CartDto, CreateCartDto, UpdateCartDto, PatchCartDto>
{
    public CartsController(ICartService service) : base(service) { }
}
