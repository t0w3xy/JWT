using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

// чтение
public class RoleDto : IHasId
{
    public int Id { get; set; }
    public string RoleName { get; set; } = "";
    public string? Description { get; set; }
}

// запись: POST
public class CreateRoleDto
{
    [Required, StringLength(50)] public string RoleName { get; set; } = "";
    [StringLength(200)] public string? Description { get; set; }
}

// запись: PUT (все поля)
public class UpdateRoleDto
{
    [Required, StringLength(50)] public string RoleName { get; set; } = "";
    [StringLength(200)] public string? Description { get; set; }
}

// запись: PATCH (все поля nullable — null значит «не менять»)
public class PatchRoleDto
{
    [StringLength(50)] public string? RoleName { get; set; }
    [StringLength(200)] public string? Description { get; set; }
}
