using Eshop.Core.Messaging;

namespace Eshop.Order.Application.Commands;

public sealed record AddOrderItemCommand(Guid OrderId, Guid ProductId, int Quantity) : ICommand;
