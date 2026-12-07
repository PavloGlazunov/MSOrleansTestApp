using Eshop.Core.Infrastructure;
using Eshop.Customer.Application;
using Eshop.Order.Application;
using Eshop.Product.Application;
using Eshop.WebAPI.Endpoints;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoDbOptions>(builder.Configuration.GetSection("MongoDb"));
builder.Services
    .AddInfrastructure()
    .AddCustomerApplication()
    .AddProductApplication()
    .AddOrderApplication();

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
