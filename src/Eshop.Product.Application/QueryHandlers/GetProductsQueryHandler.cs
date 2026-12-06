using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Product.Application.Queries;
using Eshop.Shared.DTOs;
using Mapster;

namespace Eshop.Product.Application.QueryHandlers;

public sealed class GetProductsQueryHandler(IRepository<Domain.Product> products)
    : IQueryHandler<GetProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<Result<IReadOnlyList<ProductDto>>> Handle(GetProductsQuery query, CancellationToken cancellationToken) =>
        (await products.FindAll(cancellationToken)).Adapt<List<ProductDto>>();
}
