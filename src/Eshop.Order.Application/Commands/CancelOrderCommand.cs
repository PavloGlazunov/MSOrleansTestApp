using Eshop.Core.Messaging;

namespace Eshop.Order.Application.Commands;

public sealed record CancelOrderCommand(Guid OrderId) : ICommand;
