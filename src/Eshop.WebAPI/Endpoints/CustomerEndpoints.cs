using Eshop.Core.Messaging;
using Eshop.Customer.Application.Commands;
using Eshop.Customer.Application.Queries;
using Eshop.Shared.DTOs;

namespace Eshop.WebAPI.Endpoints;

internal static class CustomerEndpoints
{
    private const string Route = "/customers";

    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route).WithTags("Customers");

        group.MapPost("/", async (RegisterCustomerCommand command,
                ICommandHandler<RegisterCustomerCommand, Guid> handler, CancellationToken ct) =>
            (await handler.Handle(command, ct)).ToCreatedResult(Route));

        group.MapGet("/", async (IQueryHandler<GetCustomersQuery, IReadOnlyList<CustomerDto>> handler, CancellationToken ct) =>
            (await handler.Handle(new GetCustomersQuery(), ct)).ToHttpResult());

        group.MapGet("/{id:guid}", async (Guid id,
                IQueryHandler<GetCustomerByIdQuery, CustomerDto> handler, CancellationToken ct) =>
            (await handler.Handle(new GetCustomerByIdQuery(id), ct)).ToHttpResult());

        group.MapPut("/{id:guid}/email", async (Guid id, ChangeEmailRequest request,
                ICommandHandler<ChangeCustomerEmailCommand> handler, CancellationToken ct) =>
            (await handler.Handle(new ChangeCustomerEmailCommand(id, request.Email), ct)).ToHttpResult());

        return app;
    }

    private sealed record ChangeEmailRequest(string Email);
}
