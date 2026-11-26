using AutoMapper;
using ShopApi.Dtos;
using ShopApi.Models;

namespace ShopApi.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ---------- Entity -> DTO (чтение) ----------
        // Первичные ключи в БД называются RoleId, UserId и т.д., а в DTO — просто Id,
        // поэтому Id мапим явно. Вложенные связи (Role, Category, User, Product...)
        // AutoMapper подхватывает по имени свойства благодаря CreateMap ниже.
        CreateMap<Role, RoleDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.RoleId));

        CreateMap<User, UserShortDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.UserId));
        CreateMap<User, UserDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.UserId));

        CreateMap<Category, CategoryShortDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.CategoryId));
        CreateMap<Category, CategoryDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.CategoryId));

        CreateMap<Product, ProductShortDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.ProductId));
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.ProductId));

        CreateMap<CartItem, CartItemDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.CartItemId));
        CreateMap<Cart, CartDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.CartId))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.CartItems));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.OrderItemId));
        CreateMap<Order, OrderDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.OrderId))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.OrderItems));

        CreateMap<ProductReservation, ReservationDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.ReservationId))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.ReleasedAt == null));

        // ---------- DTO -> Entity (запись) ----------
        // В DTO записи только Id связанных сущностей (RoleId, CategoryId...),
        // сами связанные объекты не создаются — сервис проверяет, что Id существуют.
        // Поля, которых нет в DTO (PasswordHash, CreatedAt, OrderItems...),
        // заполняет сервис в хуках BeforeCreate/BeforeUpdate.
        CreateMap<CreateRoleDto, Role>();
        CreateMap<UpdateRoleDto, Role>();
        MapPatch<PatchRoleDto, Role>();

        CreateMap<RegisterDto, User>();
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();
        MapPatch<PatchUserDto, User>();

        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();
        MapPatch<PatchCategoryDto, Category>();

        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
        MapPatch<PatchProductDto, Product>();

        CreateMap<CreateCartDto, Cart>();
        CreateMap<UpdateCartDto, Cart>();
        MapPatch<PatchCartDto, Cart>();

        CreateMap<CreateCartItemDto, CartItem>();
        CreateMap<UpdateCartItemDto, CartItem>();
        MapPatch<PatchCartItemDto, CartItem>();

        // Items (позиции заказа) сервис собирает сам: нужны цены товаров
        CreateMap<CreateOrderDto, Order>()
            .ForMember(d => d.OrderItems, o => o.Ignore());
        CreateMap<UpdateOrderDto, Order>();
        MapPatch<PatchOrderDto, Order>();

        CreateMap<CreateOrderItemDto, OrderItem>();
        CreateMap<UpdateOrderItemDto, OrderItem>();
        MapPatch<PatchOrderItemDto, OrderItem>();
    }

    // PATCH: копируем в сущность только те поля, которые пришли (не null).
    private void MapPatch<TPatch, TEntity>()
    {
        CreateMap<TPatch, TEntity>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));
    }
}
