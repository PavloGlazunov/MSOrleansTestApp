using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Customer.Application.Queries;
using Eshop.Customer.Domain;
using Eshop.Shared.DTOs;
using Mapster;

namespace Eshop.Customer.Application.QueryHandlers;

public sealed class GetCustomerByIdQueryHandler(IRepository<Domain.Customer> customers)
    : IQueryHandler<GetCustomerByIdQuery, CustomerDto>
{
    public async Task<Result<CustomerDto>> Handle(GetCustomerByIdQuery query, CancellationToken cancellationToken) =>
        await customers.FindById(query.Id, cancellationToken) is { } customer
            ? customer.Adapt<CustomerDto>()
            : CustomerErrors.NotFound(query.Id);
}
