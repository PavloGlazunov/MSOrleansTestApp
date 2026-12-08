using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Order.Application.Commands;
using Eshop.Order.Application.Grains;
using Eshop.Product.Domain;

namespace Eshop.Order.Application.CommandHandlers;

public sealed class AddOrderItemCommandHandler(IGrainFactory grains, IRepository<Product.Domain.Product> products)
    : ICommandHandler<AddOrderItemCommand>
{
    public async Task<Result> Handle(AddOrderItemCommand command, CancellationToken cancellationToken)
    {
        if (await products.FindById(command.ProductId, cancellationToken) is not { } product)
        {
            return ProductErrors.NotFound(command.ProductId);
        }

        var line = new PricedOrderLine(product.Id, product.Price.Amount, product.Price.Currency, command.Quantity);
        return (await grains.GetGrain<IOrderGrain>(command.OrderId).AddItem(line, cancellationToken)).ToResult();
    }
}
