using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Order.Application.Queries;
using Eshop.Shared.DTOs;
using Mapster;

namespace Eshop.Order.Application.QueryHandlers;

public sealed class GetOrdersQueryHandler(IRepository<Domain.Order> orders)
    : IQueryHandler<GetOrdersQuery, IReadOnlyList<OrderDto>>
{
    public async Task<Result<IReadOnlyList<OrderDto>>> Handle(GetOrdersQuery query, CancellationToken cancellationToken) =>
        (await orders.FindAll(cancellationToken)).Adapt<List<OrderDto>>();
}
