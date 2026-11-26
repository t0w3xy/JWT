using Microsoft.AspNetCore.Authorization;
using ShopApi.Auth;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Dtos;
using ShopApi.Services;

namespace ShopApi.Controllers;

// /api/categories: каталог читают все (в т.ч. анонимно), изменять может только Admin
[Authorize(Policy = Policies.AdminOnly)]
public class CategoriesController : CrudController<CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto>
{
    public CategoriesController(ICategoryService service) : base(service) { }

    [AllowAnonymous]
    public override Task<ActionResult<List<CategoryDto>>> GetAll(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default) =>
        base.GetAll(page, pageSize, cancellationToken);

    [AllowAnonymous]
    public override Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken cancellationToken) =>
        base.GetById(id, cancellationToken);
}
