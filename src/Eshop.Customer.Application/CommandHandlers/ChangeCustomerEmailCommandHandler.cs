using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Customer.Application.Commands;
using Eshop.Customer.Domain;

namespace Eshop.Customer.Application.CommandHandlers;

public sealed class ChangeCustomerEmailCommandHandler(IRepository<Domain.Customer> customers, IEventPublisher publisher)
    : ICommandHandler<ChangeCustomerEmailCommand>
{
    public async Task<Result> Handle(ChangeCustomerEmailCommand command, CancellationToken cancellationToken)
    {
        if (await customers.FindById(command.CustomerId, cancellationToken) is not { } customer)
        {
            return CustomerErrors.NotFound(command.CustomerId);
        }

        if (Email.Create(command.Email).IsError(out var error, out var email))
        {
            return error;
        }

        if (await customers.Any(c => c.Email.Value == email.Value && c.Id != customer.Id, cancellationToken))
        {
            return CustomerErrors.EmailTaken(email);
        }

        customer.ChangeEmail(email);
        await customers.Update(customer, cancellationToken);
        await publisher.Publish(customer.DequeueEvents(), cancellationToken);
        return Result.Ok;
    }
}
