using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Order.Application.Commands;
using Eshop.Order.Domain;
using Eshop.Product.Domain;

namespace Eshop.Order.Application.CommandHandlers;

public sealed class AddOrderItemCommandHandler(
    IRepository<Domain.Order> orders,
    IRepository<Product.Domain.Product> products,
    IEventPublisher publisher)
    : ICommandHandler<AddOrderItemCommand>
{
    public async Task<Result> Handle(AddOrderItemCommand command, CancellationToken cancellationToken)
    {
        if (await orders.FindById(command.OrderId, cancellationToken) is not { } order)
        {
            return OrderErrors.NotFound(command.OrderId);
        }

        if (await products.FindById(command.ProductId, cancellationToken) is not { } product)
        {
            return ProductErrors.NotFound(command.ProductId);
        }

        if (order.AddItem(product.Id, product.Price, command.Quantity) is Error error)
        {
            return error;
        }

        await orders.Update(order, cancellationToken);
        await publisher.Publish(order.DequeueEvents(), cancellationToken);
        return Result.Ok;
    }
}
