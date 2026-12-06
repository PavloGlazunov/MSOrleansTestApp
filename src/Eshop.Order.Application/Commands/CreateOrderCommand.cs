using Eshop.Core.Messaging;

namespace Eshop.Order.Application.Commands;

public sealed record CreateOrderCommand(Guid CustomerId, IReadOnlyList<OrderLine> Items) : ICommand<Guid>;

public sealed record OrderLine(Guid ProductId, int Quantity);
