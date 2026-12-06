using Eshop.Core.Messaging;
using Eshop.Shared.DTOs;

namespace Eshop.Order.Application.Queries;

public sealed record GetOrdersQuery : IQuery<IReadOnlyList<OrderDto>>;
