using System.Net;
using System.Net.Http.Json;
using Eshop.Customer.Application.Commands;
using Eshop.Product.Application.Commands;
using Eshop.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Eshop.IntegrationTests;

public abstract class ApiTest(EshopApiFactory factory)
{
    protected EshopApiFactory Factory { get; } = factory;
    protected HttpClient Client { get; } = factory.CreateClient();
    protected static CancellationToken Ct => TestContext.Current.CancellationToken;

    protected static string UniqueEmail() => $"{Guid.NewGuid():N}@example.com";
    protected static string UniqueSku() => $"sku-{Guid.NewGuid():N}"[..20];

    protected async Task<Guid> CreateCustomer(string? email = null)
    {
        var response = await Client.PostAsJsonAsync("/customers", new RegisterCustomerCommand(email ?? UniqueEmail(), "John"), Ct);
        return await ReadCreated(response);
    }

    protected async Task<Guid> CreateProduct(decimal price, string currency = "USD", string? sku = null)
    {
        var command = new CreateProductCommand("Widget", new MoneyDto(price, currency), sku ?? UniqueSku());
        return await ReadCreated(await Client.PostAsJsonAsync("/products", command, Ct));
    }

    protected async Task<T> Get<T>(string url)
    {
        var response = await Client.GetAsync(url, Ct);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<T>(Ct))!;
    }

    protected static void AssertNoContent(HttpResponseMessage response) =>
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

    protected static async Task AssertProblem(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(Ct);
        Assert.Equal(code, problem!.Title);
    }

    private static async Task<Guid> ReadCreated(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = await response.Content.ReadFromJsonAsync<Guid>(Ct);
        Assert.EndsWith($"/{id}", response.Headers.Location!.ToString());
        return id;
    }
}
