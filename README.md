# MSOrleansTestApp

A learning project. I'm building a small e-shop to practice Domain-Driven Design and CQRS on .NET, with the end goal of adding actors through Microsoft Orleans.

The work is split into stages. Stage 1 is a DDD + CQRS base. Stage 2 adds Microsoft Orleans on top of it: orders are now handled by an `OrderGrain` (see "Stage 2: Orleans" below). Customer and Product are still plain handlers over the repository.

## Stage 1 at a glance

- .NET 11 and C# 15
- Three bounded contexts: Customer, Product and Order
- Commands and queries with a MediatR-style contract, but no mediator: endpoints call handlers directly
- Result pattern built on C# 15 `union` types instead of exceptions for expected failures
- Domain events published after an aggregate is saved
- MongoDB for persistence, one generic repository
- ASP.NET Core minimal APIs, OpenAPI and a Scalar UI
- xUnit v3 unit tests

## Solution layout

```
src/
  Eshop.Core                  shared kernel: Result, messaging, AggregateRoot, Money, MongoDB infrastructure
  Eshop.Shared                DTO records returned by the API
  Eshop.Customer              Customer domain
  Eshop.Customer.Application  Customer commands, queries, handlers, mapping
  Eshop.Product               Product domain
  Eshop.Product.Application   Product commands, queries, handlers, mapping
  Eshop.Order                 Order domain
  Eshop.Order.Application     Order commands, queries, handlers, event handlers, mapping, IOrderGrain (port)
  Eshop.Order.Infrastructure  OrderGrain, Orleans serializer surrogates, Order MongoDB mapping
  Eshop.WebAPI                the single HTTP host
tests/
  Eshop.UnitTests
```

Each context has a domain project and an application project; Order also has an infrastructure project (dependencies point inward: Infrastructure -> Application -> Domain). The Order domain knows customers and products only by id. When an order is created or an item is added, `Eshop.Order.Application` loads the customer and product through their repositories, checks that they exist and takes the current product price.

## How a request flows

```
minimal API endpoint -> command/query handler -> domain -> IRepository<T> -> MongoDB
                                              \-> IEventPublisher -> IEventHandler<T>
```

### Commands and queries without a mediator

`Eshop.Core/Messaging` keeps MediatR's shape so the code reads the same way:

```csharp
public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
```

On top of that there are `ICommand`, `ICommand<T>` and `IQuery<T>`, with `ICommandHandler<>`, `ICommandHandler<,>` and `IQueryHandler<,>` to match. `AddHandlers(assembly)` registers every handler it finds by reflection. An endpoint asks DI for the exact handler it needs, so nothing sits between the endpoint and the handler:

```csharp
group.MapPost("/{id:guid}/confirm", async (Guid id,
        ICommandHandler<ConfirmOrderCommand> handler, CancellationToken ct) =>
    (await handler.Handle(new ConfirmOrderCommand(id), ct)).ToHttpResult());
```

### Result pattern with unions

Expected failures (bad input, missing entities, invalid state changes) come back as values, not exceptions:

```csharp
public union Result(Success, Error);
public union Result<T>(T, Error) where T : notnull;
```

Values and errors convert implicitly, so a handler can `return order.Id;` or `return OrderErrors.Empty;`. Callers either pattern match (`switch { Error e => ..., T v => ... }`) or use the early-return helper:

```csharp
if (Email.Create(command.Email).IsError(out var error, out var email))
{
    return error;
}
```

Every `Error` has a code such as `Order.NotDraft` and a type. The Web API maps `Validation`, `NotFound` and `Conflict` to 400, 404 and 409 ProblemDetails responses.

### Domain model

Value objects (`Money`, `Sku`, `Email`), events, commands, queries and DTOs are records. Entities and aggregates are classes. Both use private constructors and a `static Result<X> Create(...)` factory, so an invalid object can't be built.

An order starts as `Draft`. While it's a draft you can add items (adding the same product again increases the quantity, and all items must be in one currency) and remove them. A draft with items can be confirmed. Any order that isn't already cancelled can be cancelled.

### Domain events

Aggregates inherit from `AggregateRoot` and call `Raise(event)`. After saving, a command handler calls `publisher.Publish(aggregate.DequeueEvents(), ct)`, and `EventPublisher` runs every registered `IEventHandler<TEvent>` for that event type. For now the Order event handlers just log confirmations and cancellations.

### Persistence

`MongoRepository<T>` is the single repository implementation. It stores each aggregate type in a `{TypeName}Collection` collection. Domain classes have no MongoDB attributes; the driver works with their private constructors and setters directly. The only explicit map is for the order items backing field. Enums are stored as strings, Guids in the standard representation and decimals as Decimal128.

Domain objects are mapped to DTOs with Mapster. Mapping only goes from the domain to DTOs; anything coming in goes through the domain factories.

## API

| Method | Route | Purpose |
| --- | --- | --- |
| POST | `/customers` | Register a customer |
| GET | `/customers`, `/customers/{id}` | List customers, get one |
| PUT | `/customers/{id}/email` | Change a customer's email |
| POST | `/products` | Create a product |
| GET | `/products`, `/products/{id}` | List products, get one |
| PUT | `/products/{id}/price` | Change a product's price |
| POST | `/orders` | Create an order, optionally with items |
| GET | `/orders`, `/orders/{id}` | List orders, get one |
| POST | `/orders/{id}/items` | Add an item |
| DELETE | `/orders/{id}/items/{productId}` | Remove an item |
| POST | `/orders/{id}/confirm` | Confirm a draft order |
| POST | `/orders/{id}/cancel` | Cancel an order |

## Running it

You need the .NET 11 SDK and MongoDB on `localhost:27017`. I run MongoDB in Podman:

```bash
podman run -d --name eshop-mongo -p 27017:27017 -v eshop-mongo-data:/data/db docker.io/library/mongo:8
# later runs: podman start eshop-mongo
```

Then:

```bash
dotnet build MSOrleansTestApp.slnx
dotnet run --project src/Eshop.WebAPI
```

To run MongoDB and the API together in containers instead:

```bash
podman compose up -d --build   # or: docker compose up -d --build
```

The API is then on `http://localhost:5082` (override with `API_PORT`), MongoDB on `localhost:27017` (`MONGO_PORT`). Data lives in the `mongo-data` volume. Stop with `podman compose down`.

In Development the API listens on `http://localhost:5082`, the Scalar UI is at `/scalar` and the OpenAPI document is at `/openapi/v1.json`. The connection string is `ConnectionStrings:eshop` in `src/Eshop.WebAPI/appsettings.Development.json` (database name is part of the URL). Outside Development there is no default: set `ConnectionStrings__eshop`, otherwise the host fails at startup.

### Aspire

`Eshop.AppHost` starts MongoDB (own container, random host port, `eshop-aspire-mongo-data` volume) and the API with one command, and opens the Aspire dashboard with logs, traces (HTTP -> Orleans grain -> Mongo) and metrics:

```bash
dotnet run --project src/Eshop.AppHost   # Podman must be running (ASPIRE_CONTAINER_RUNTIME=podman is set in launchSettings.json)
```

The dashboard URL is printed to the console. `Eshop.ServiceDefaults` holds OpenTelemetry and the `/health` and `/alive` endpoints (Development only). Aspire is dev orchestration only; compose and the Dockerfile stay the deployment path.

## Tests

Both test projects use xUnit v3 on Microsoft.Testing.Platform (enabled in `global.json`).

`tests/Eshop.UnitTests` covers domain rules, command handlers with an in-memory repository, mapping, event publishing and BSON round-trips of the aggregates. It doesn't need MongoDB.

`tests/Eshop.IntegrationTests` runs the real API in memory with `WebApplicationFactory` against a MongoDB container started by Testcontainers. It checks every endpoint over HTTP, including the error responses, and looks at the stored documents. One container serves the whole run, and each test creates its own data with unique emails and SKUs. You need a Docker-compatible engine. Podman works too, as long as it exposes the `docker_engine` pipe or `DOCKER_HOST` points at it.

```bash
dotnet test --solution MSOrleansTestApp.slnx
dotnet test --project tests/Eshop.UnitTests --filter-class "*OrderTests"
dotnet test --project tests/Eshop.IntegrationTests
```

## Stage 2: Orleans

Problem in stage 1: order handlers load the aggregate, change it and replace the document, with no concurrency control. Two parallel `POST /orders/{id}/items` could overwrite each other. Now there is one `OrderGrain` per order id (interface `IOrderGrain` in `Eshop.Order.Application/Grains`, implementation in `Eshop.Order.Infrastructure/Grains`). A grain processes one call at a time, so all changes to one order are serialized.

```
endpoint -> handler -> IOrderGrain -> Order (domain) -> IRepository<Order> -> MongoDB
                                  \-> IEventPublisher -> IEventHandler<T>
```

- **Handlers** still do the cross-aggregate reads (customer exists, current product price) and then call the grain with already priced lines (`PricedOrderLine`). Confirm, cancel and remove are one-line forwards.
- **The grain** loads the order from `IRepository<Order>` on activation, applies the domain method, saves with `Update`, then publishes the events. If saving throws, the grain deactivates itself so the next call reloads the stored state instead of using a change that never reached the database.
- **Storage** is unchanged: no Orleans storage provider, the same `OrderCollection` documents, and query handlers still read MongoDB directly (the read side of CQRS).
- **Results across grain calls:** the `Result` union does not cross the grain boundary. Grain methods return `Error?` (`null` means success) and handlers convert it back with `ToResult()`. `Error` is serialized through a surrogate (`ErrorSurrogate`), so `Eshop.Core` has no Orleans dependency.
- **Hosting:** the silo runs inside `Eshop.WebAPI` (`UseOrleans`, localhost clustering). It listens on ports 11111 (silo) and 30000 (gateway) by default; override with `Orleans:SiloPort` / `Orleans:GatewayPort`. The integration tests use 21111/31000, so they can run next to a local API. Run only one API instance per machine (or give each its own ports).

Unit tests for the order handlers run against an in-process silo (`Microsoft.Orleans.TestingHost`) with a fake repository that stores BSON snapshots, so they also cover lost updates and the failed-save path. Integration tests include 20 parallel add-item requests that must all be counted.

## Next stage

Not planned yet. Candidates: grains for Customer and Product, stock reservation on confirm, Orleans streams for domain events, a separate silo host.
