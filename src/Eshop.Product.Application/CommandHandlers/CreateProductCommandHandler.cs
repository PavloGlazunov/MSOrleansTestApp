using Eshop.Core.Domain;
using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Product.Application.Commands;
using Eshop.Product.Domain;

namespace Eshop.Product.Application.CommandHandlers;

public sealed class CreateProductCommandHandler(IRepository<Domain.Product> products, IEventPublisher publisher)
    : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        if (Money.Create(command.Price.Amount, command.Price.Currency).IsError(out var error, out var price))
        {
            return error;
        }

        if (Sku.Create(command.Sku).IsError(out error, out var sku))
        {
            return error;
        }

        if (await products.Any(p => p.Sku.Value == sku.Value, cancellationToken))
        {
            return ProductErrors.SkuTaken(sku);
        }

        if (Domain.Product.Create(command.Name, price, sku).IsError(out error, out var product))
        {
            return error;
        }

        await products.Add(product, cancellationToken);
        await publisher.Publish(product.DequeueEvents(), cancellationToken);
        return product.Id;
    }
}
