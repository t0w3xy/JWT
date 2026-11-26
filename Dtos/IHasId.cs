namespace ShopApi.Dtos;

/// <summary>Маркер для DTO чтения: нужен базовому контроллеру, чтобы собрать Location при 201 Created.</summary>
public interface IHasId
{
    int Id { get; }
}
