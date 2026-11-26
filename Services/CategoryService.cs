using AutoMapper;
using ShopApi.Dtos;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public interface ICategoryService : ICrudService<CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto> { }

public class CategoryService
    : CrudService<Category, CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto>, ICategoryService
{
    public CategoryService(ICategoryRepository repository, IMapper mapper) : base(repository, mapper) { }

    protected override Task BeforeCreateAsync(Category category, CreateCategoryDto dto, CancellationToken ct) =>
        ValidateParentAsync(category, ct);

    protected override Task BeforeUpdateAsync(Category category, UpdateCategoryDto dto, CancellationToken ct) =>
        ValidateParentAsync(category, ct);

    protected override Task BeforePatchAsync(Category category, PatchCategoryDto dto, CancellationToken ct) =>
        dto.ParentCategoryId is null ? Task.CompletedTask : ValidateParentAsync(category, ct);

    private async Task ValidateParentAsync(Category category, CancellationToken ct)
    {
        if (category.ParentCategoryId is not int parentId) return;

        if (parentId == category.CategoryId)
            throw new InvalidOperationException("Категория не может быть родителем самой себя.");

        if (!await Repository.ExistsAsync(parentId, ct))
            throw new InvalidOperationException($"Родительская категория с Id {parentId} не найдена.");
    }
}
