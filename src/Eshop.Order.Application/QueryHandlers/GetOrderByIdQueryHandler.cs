using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Order.Application.Queries;
using Eshop.Order.Domain;
using Eshop.Shared.DTOs;
using Mapster;

namespace Eshop.Order.Application.QueryHandlers;

public sealed class GetOrderByIdQueryHandler(IRepository<Domain.Order> orders)
    : IQueryHandler<GetOrderByIdQuery, OrderDto>
{
    public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery query, CancellationToken cancellationToken) =>
        await orders.FindById(query.Id, cancellationToken) is { } order
            ? order.Adapt<OrderDto>()
            : OrderErrors.NotFound(query.Id);
}
