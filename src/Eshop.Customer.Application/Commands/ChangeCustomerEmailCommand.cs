using Eshop.Core.Messaging;

namespace Eshop.Customer.Application.Commands;

public sealed record ChangeCustomerEmailCommand(Guid CustomerId, string Email) : ICommand;
