using Eshop.Core.Messaging;

namespace Eshop.Order.Application.Commands;

public sealed record CreateOrderCommand(Guid CustomerId, IReadOnlyList<OrderLine> Items) : ICommand<Guid>;
