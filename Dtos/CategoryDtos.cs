using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

public class CategoryShortDto
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = "";
}

// чтение (с вложенной родительской категорией)
public class CategoryDto : IHasId
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = "";
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public CategoryShortDto? ParentCategory { get; set; }
}

public class CreateCategoryDto
{
    [Required, StringLength(100)] public string CategoryName { get; set; } = "";
    [StringLength(500)] public string? Description { get; set; }
    public int? ParentCategoryId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateCategoryDto
{
    [Required, StringLength(100)] public string CategoryName { get; set; } = "";
    [StringLength(500)] public string? Description { get; set; }
    public int? ParentCategoryId { get; set; }
    public bool IsActive { get; set; }
}

public class PatchCategoryDto
{
    [StringLength(100)] public string? CategoryName { get; set; }
    [StringLength(500)] public string? Description { get; set; }
    public int? ParentCategoryId { get; set; }
    public bool? IsActive { get; set; }
}
