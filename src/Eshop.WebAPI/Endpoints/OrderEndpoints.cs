using Eshop.Core.Messaging;
using Eshop.Order.Application.Commands;
using Eshop.Order.Application.Queries;
using Eshop.Shared.DTOs;

namespace Eshop.WebAPI.Endpoints;

internal static class OrderEndpoints
{
    private const string Route = "/orders";

    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route).WithTags("Orders");

        group.MapPost("/", async (CreateOrderCommand command,
                ICommandHandler<CreateOrderCommand, Guid> handler, CancellationToken ct) =>
            (await handler.Handle(command, ct)).ToCreatedResult(Route));

        group.MapGet("/", async (IQueryHandler<GetOrdersQuery, IReadOnlyList<OrderDto>> handler, CancellationToken ct) =>
            (await handler.Handle(new GetOrdersQuery(), ct)).ToHttpResult());

        group.MapGet("/{id:guid}", async (Guid id,
                IQueryHandler<GetOrderByIdQuery, OrderDto> handler, CancellationToken ct) =>
            (await handler.Handle(new GetOrderByIdQuery(id), ct)).ToHttpResult());

        group.MapPost("/{id:guid}/items", async (Guid id, AddItemRequest request,
                ICommandHandler<AddOrderItemCommand> handler, CancellationToken ct) =>
            (await handler.Handle(new AddOrderItemCommand(id, request.ProductId, request.Quantity), ct)).ToHttpResult());

        group.MapDelete("/{id:guid}/items/{productId:guid}", async (Guid id, Guid productId,
                ICommandHandler<RemoveOrderItemCommand> handler, CancellationToken ct) =>
            (await handler.Handle(new RemoveOrderItemCommand(id, productId), ct)).ToHttpResult());

        group.MapPost("/{id:guid}/confirm", async (Guid id,
                ICommandHandler<ConfirmOrderCommand> handler, CancellationToken ct) =>
            (await handler.Handle(new ConfirmOrderCommand(id), ct)).ToHttpResult());

        group.MapPost("/{id:guid}/cancel", async (Guid id,
                ICommandHandler<CancelOrderCommand> handler, CancellationToken ct) =>
            (await handler.Handle(new CancelOrderCommand(id), ct)).ToHttpResult());

        return app;
    }

    private sealed record AddItemRequest(Guid ProductId, int Quantity);
}
