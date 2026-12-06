using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Customer.Domain;
using Eshop.Order.Application.Commands;
using Eshop.Product.Domain;

namespace Eshop.Order.Application.CommandHandlers;

public sealed class CreateOrderCommandHandler(
    IRepository<Domain.Order> orders,
    IRepository<Customer.Domain.Customer> customers,
    IRepository<Product.Domain.Product> products,
    IEventPublisher publisher)
    : ICommandHandler<CreateOrderCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        if (await customers.FindById(command.CustomerId, cancellationToken) is null)
        {
            return CustomerErrors.NotFound(command.CustomerId);
        }

        var order = Domain.Order.Create(command.CustomerId);

        foreach (var line in command.Items)
        {
            if (await products.FindById(line.ProductId, cancellationToken) is not { } product)
            {
                return ProductErrors.NotFound(line.ProductId);
            }

            if (order.AddItem(product.Id, product.Price, line.Quantity) is Error error)
            {
                return error;
            }
        }

        await orders.Add(order, cancellationToken);
        await publisher.Publish(order.DequeueEvents(), cancellationToken);
        return order.Id;
    }
}
