using Eshop.Core.Messaging;
using Eshop.Shared.DTOs;

namespace Eshop.Customer.Application.Queries;

public sealed record GetCustomerByIdQuery(Guid Id) : IQuery<CustomerDto>;
