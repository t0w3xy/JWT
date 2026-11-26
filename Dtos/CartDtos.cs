namespace ShopApi.Dtos;

// чтение (с вложенными пользователем и позициями корзины)
public class CartDto : IHasId
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public UserShortDto User { get; set; } = null!;
    public List<CartItemDto> Items { get; set; } = new();
}

public class CreateCartDto
{
    public int UserId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateCartDto
{
    public int UserId { get; set; }
    public bool IsActive { get; set; }
}

public class PatchCartDto
{
    public int? UserId { get; set; }
    public bool? IsActive { get; set; }
}
