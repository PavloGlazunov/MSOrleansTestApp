using Eshop.Core.Messaging;
using Eshop.Product.Application.Commands;
using Eshop.Product.Application.Queries;
using Eshop.Shared.DTOs;

namespace Eshop.WebAPI.Endpoints;

internal static class ProductEndpoints
{
    private const string Route = "/products";

    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route).WithTags("Products");

        group.MapPost("/", async (CreateProductCommand command,
                ICommandHandler<CreateProductCommand, Guid> handler, CancellationToken ct) =>
            (await handler.Handle(command, ct)).ToCreatedResult(Route));

        group.MapGet("/", async (IQueryHandler<GetProductsQuery, IReadOnlyList<ProductDto>> handler, CancellationToken ct) =>
            (await handler.Handle(new GetProductsQuery(), ct)).ToHttpResult());

        group.MapGet("/{id:guid}", async (Guid id,
                IQueryHandler<GetProductByIdQuery, ProductDto> handler, CancellationToken ct) =>
            (await handler.Handle(new GetProductByIdQuery(id), ct)).ToHttpResult());

        group.MapPut("/{id:guid}/price", async (Guid id, MoneyDto price,
                ICommandHandler<ChangeProductPriceCommand> handler, CancellationToken ct) =>
            (await handler.Handle(new ChangeProductPriceCommand(id, price), ct)).ToHttpResult());

        return app;
    }
}
