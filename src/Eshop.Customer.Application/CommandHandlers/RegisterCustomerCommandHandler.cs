using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Customer.Application.Commands;
using Eshop.Customer.Domain;

namespace Eshop.Customer.Application.CommandHandlers;

public sealed class RegisterCustomerCommandHandler(IRepository<Domain.Customer> customers, IEventPublisher publisher)
    : ICommandHandler<RegisterCustomerCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RegisterCustomerCommand command, CancellationToken cancellationToken)
    {
        if (Email.Create(command.Email).IsError(out var error, out var email))
        {
            return error;
        }

        if (await customers.Any(c => c.Email.Value == email.Value, cancellationToken))
        {
            return CustomerErrors.EmailTaken(email);
        }

        if (Domain.Customer.Create(email, command.Name).IsError(out error, out var customer))
        {
            return error;
        }

        await customers.Add(customer, cancellationToken);
        await publisher.Publish(customer.DequeueEvents(), cancellationToken);
        return customer.Id;
    }
}
