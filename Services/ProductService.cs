using AutoMapper;
using ShopApi.Dtos;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public interface IProductService : ICrudService<ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto> { }

public class ProductService
    : CrudService<Product, ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto>, IProductService
{
    private readonly ICategoryRepository _categories;

    public ProductService(IProductRepository repository, ICategoryRepository categories, IMapper mapper)
        : base(repository, mapper)
    {
        _categories = categories;
    }

    protected override async Task BeforeCreateAsync(Product product, CreateProductDto dto, CancellationToken ct)
    {
        await EnsureCategoryExistsAsync(dto.CategoryId, ct);
        product.CreatedAt = DateTime.UtcNow;
    }

    protected override Task BeforeUpdateAsync(Product product, UpdateProductDto dto, CancellationToken ct) =>
        EnsureCategoryExistsAsync(dto.CategoryId, ct);

    protected override Task BeforePatchAsync(Product product, PatchProductDto dto, CancellationToken ct) =>
        dto.CategoryId is int categoryId ? EnsureCategoryExistsAsync(categoryId, ct) : Task.CompletedTask;

    private async Task EnsureCategoryExistsAsync(int categoryId, CancellationToken ct)
    {
        if (!await _categories.ExistsAsync(categoryId, ct))
            throw new InvalidOperationException($"Категория с Id {categoryId} не найдена.");
    }
}
