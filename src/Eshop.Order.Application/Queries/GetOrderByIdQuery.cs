using Eshop.Core.Messaging;
using Eshop.Shared.DTOs;

namespace Eshop.Order.Application.Queries;

public sealed record GetOrderByIdQuery(Guid Id) : IQuery<OrderDto>;
