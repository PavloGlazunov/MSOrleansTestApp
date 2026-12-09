using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Customer.Domain;
using Eshop.Order.Application.Commands;
using Eshop.Order.Application.Grains;
using Eshop.Product.Domain;

namespace Eshop.Order.Application.CommandHandlers;

public sealed class CreateOrderCommandHandler(
    IGrainFactory grains,
    IRepository<Customer.Domain.Customer> customers,
    IRepository<Product.Domain.Product> products)
    : ICommandHandler<CreateOrderCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        if (await customers.FindById(command.CustomerId, cancellationToken) is null)
        {
            return CustomerErrors.NotFound(command.CustomerId);
        }

        var lines = new List<PricedOrderLine>(command.Items.Count);

        foreach (var line in command.Items)
        {
            if (await products.FindById(line.ProductId, cancellationToken) is not { } product)
            {
                return ProductErrors.NotFound(line.ProductId);
            }

            lines.Add(new PricedOrderLine(product.Id, product.Price.Amount, product.Price.Currency, line.Quantity));
        }

        var orderId = Guid.NewGuid();
        var error = await grains.GetGrain<IOrderGrain>(orderId).Create(command.CustomerId, [.. lines], cancellationToken);
        if (error is not null)
        {
            return error;
        }

        return orderId;
    }
}
