namespace Eshop.Shared.DTOs;

public sealed record OrderDto(
    Guid Id,
    Guid CustomerId,
    string Status,
    IReadOnlyList<OrderItemDto> Items,
    decimal Total,
    string? Currency);

public sealed record OrderItemDto(Guid ProductId, MoneyDto UnitPrice, int Quantity);
