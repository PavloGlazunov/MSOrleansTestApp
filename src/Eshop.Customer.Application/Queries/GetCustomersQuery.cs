using Eshop.Core.Messaging;
using Eshop.Shared.DTOs;

namespace Eshop.Customer.Application.Queries;

public sealed record GetCustomersQuery : IQuery<IReadOnlyList<CustomerDto>>;
