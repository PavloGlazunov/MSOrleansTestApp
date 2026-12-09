using Eshop.Core.Infrastructure;
using Eshop.Customer.Application;
using Eshop.Order.Application;
using Eshop.Order.Infrastructure;
using Eshop.Product.Application;
using Eshop.WebAPI.Endpoints;
using MongoDB.Driver;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddMongoDBClient("eshop");

// Ports are read lazily from the host context: overrides added after Program starts (WebApplicationFactory) only show up there.
builder.Host.UseOrleans((context, silo) => silo
    .UseLocalhostClustering(
        siloPort: context.Configuration.GetValue("Orleans:SiloPort", 11111),
        gatewayPort: context.Configuration.GetValue("Orleans:GatewayPort", 30000))
    .AddActivityPropagation()); // links HTTP -> grain call -> Mongo spans into one trace

builder.Services
    .AddInfrastructure()
    .AddCustomerApplication()
    .AddProductApplication()
    .AddOrderApplication()
    .AddOrderInfrastructure();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

// Aspire resolves the Mongo client lazily: fail at startup (not on the first request) when ConnectionStrings:eshop is missing.
_ = app.Services.GetRequiredService<IMongoDatabase>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapDefaultEndpoints();
app.MapCustomerEndpoints();
app.MapProductEndpoints();
app.MapOrderEndpoints();

app.Run();

public partial class Program;
