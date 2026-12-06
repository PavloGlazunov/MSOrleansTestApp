using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Customer.Application.Queries;
using Eshop.Shared.DTOs;
using Mapster;

namespace Eshop.Customer.Application.QueryHandlers;

public sealed class GetCustomersQueryHandler(IRepository<Domain.Customer> customers)
    : IQueryHandler<GetCustomersQuery, IReadOnlyList<CustomerDto>>
{
    public async Task<Result<IReadOnlyList<CustomerDto>>> Handle(GetCustomersQuery query, CancellationToken cancellationToken) =>
        (await customers.FindAll(cancellationToken)).Adapt<List<CustomerDto>>();
}
