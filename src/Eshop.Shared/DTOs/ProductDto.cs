namespace Eshop.Shared.DTOs;

public sealed record ProductDto(Guid Id, string Name, MoneyDto Price, string Sku);
