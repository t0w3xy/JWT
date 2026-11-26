using Microsoft.AspNetCore.Authorization;
using ShopApi.Auth;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Dtos;
using ShopApi.Services;

namespace ShopApi.Controllers;

// /api/products: каталог читают все (в т.ч. анонимно), изменять может только Admin
[Authorize(Policy = Policies.AdminOnly)]
public class ProductsController : CrudController<ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto>
{
    public ProductsController(IProductService service) : base(service) { }

    [AllowAnonymous]
    public override Task<ActionResult<List<ProductDto>>> GetAll(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default) =>
        base.GetAll(page, pageSize, cancellationToken);

    [AllowAnonymous]
    public override Task<ActionResult<ProductDto>> GetById(int id, CancellationToken cancellationToken) =>
        base.GetById(id, cancellationToken);
}
