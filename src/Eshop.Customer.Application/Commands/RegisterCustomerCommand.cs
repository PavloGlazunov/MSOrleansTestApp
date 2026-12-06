using Eshop.Core.Messaging;

namespace Eshop.Customer.Application.Commands;

public sealed record RegisterCustomerCommand(string Email, string Name) : ICommand<Guid>;
