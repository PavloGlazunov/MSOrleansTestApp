using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Product.Application.Queries;
using Eshop.Product.Domain;
using Eshop.Shared.DTOs;
using Mapster;

namespace Eshop.Product.Application.QueryHandlers;

public sealed class GetProductByIdQueryHandler(IRepository<Domain.Product> products)
    : IQueryHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<Result<ProductDto>> Handle(GetProductByIdQuery query, CancellationToken cancellationToken) =>
        await products.FindById(query.Id, cancellationToken) is { } product
            ? product.Adapt<ProductDto>()
            : ProductErrors.NotFound(query.Id);
}
