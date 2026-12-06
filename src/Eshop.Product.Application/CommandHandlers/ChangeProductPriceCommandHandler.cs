using Eshop.Core.Domain;
using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Product.Application.Commands;
using Eshop.Product.Domain;

namespace Eshop.Product.Application.CommandHandlers;

public sealed class ChangeProductPriceCommandHandler(IRepository<Domain.Product> products, IEventPublisher publisher)
    : ICommandHandler<ChangeProductPriceCommand>
{
    public async Task<Result> Handle(ChangeProductPriceCommand command, CancellationToken cancellationToken)
    {
        if (await products.FindById(command.ProductId, cancellationToken) is not { } product)
        {
            return ProductErrors.NotFound(command.ProductId);
        }

        if (Money.Create(command.Price.Amount, command.Price.Currency).IsError(out var error, out var price))
        {
            return error;
        }

        product.ChangePrice(price);
        await products.Update(product, cancellationToken);
        await publisher.Publish(product.DequeueEvents(), cancellationToken);
        return Result.Ok;
    }
}
