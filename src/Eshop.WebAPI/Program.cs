using Eshop.Core.Infrastructure;
using Eshop.Customer.Application;
using Eshop.Order.Application;
using Eshop.Order.Infrastructure;
using Eshop.Product.Application;
using Eshop.WebAPI.Endpoints;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Ports are read lazily from the host context: overrides added after Program starts (WebApplicationFactory) only show up there.
builder.Host.UseOrleans((context, silo) => silo.UseLocalhostClustering(
    siloPort: context.Configuration.GetValue("Orleans:SiloPort", 11111),
    gatewayPort: context.Configuration.GetValue("Orleans:GatewayPort", 30000)));

builder.Services.Configure<MongoDbOptions>(builder.Configuration.GetSection("MongoDb"));
builder.Services
    .AddInfrastructure()
    .AddCustomerApplication()
    .AddProductApplication()
    .AddOrderApplication()
    .AddOrderInfrastructure();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapCustomerEndpoints();
app.MapProductEndpoints();
app.MapOrderEndpoints();

app.Run();

public partial class Program;
