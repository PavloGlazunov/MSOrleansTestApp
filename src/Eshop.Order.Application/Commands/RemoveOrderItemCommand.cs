using Eshop.Core.Messaging;

namespace Eshop.Order.Application.Commands;

public sealed record RemoveOrderItemCommand(Guid OrderId, Guid ProductId) : ICommand;
