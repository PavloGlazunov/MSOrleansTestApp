namespace Eshop.Shared.DTOs;

public sealed record OrderItemDto(Guid ProductId, MoneyDto UnitPrice, int Quantity);
