namespace Eshop.Order.Application.Commands;

public sealed record OrderLine(Guid ProductId, int Quantity);
