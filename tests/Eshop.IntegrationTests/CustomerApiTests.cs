using System.Net;
using System.Net.Http.Json;
using Eshop.Customer.Application.Commands;
using Eshop.Shared.DTOs;

namespace Eshop.IntegrationTests;

public class CustomerApiTests(EshopApiFactory factory) : ApiTest(factory)
{
    [Fact]
    public async Task Register_ThenGet_ReturnsNormalizedEmail()
    {
        var email = UniqueEmail();
        var id = await CreateCustomer(email.ToUpperInvariant());

        var customer = await Get<CustomerDto>($"/customers/{id}");

        Assert.Equal(new CustomerDto(id, email, "John"), customer);
        Assert.Contains(await Get<List<CustomerDto>>("/customers"), c => c.Id == id);
    }

    [Fact]
    public async Task Register_DuplicateEmailInOtherCase_Returns409()
    {
        var email = UniqueEmail();
        await CreateCustomer(email);

        var response = await Client.PostAsJsonAsync("/customers", new RegisterCustomerCommand(email.ToUpperInvariant(), "Jane"), Ct);

        await AssertProblem(response, HttpStatusCode.Conflict, "Customer.EmailTaken");
    }

    [Fact]
    public async Task Register_InvalidEmail_Returns400()
    {
        var response = await Client.PostAsJsonAsync("/customers", new RegisterCustomerCommand("bad", "X"), Ct);

        await AssertProblem(response, HttpStatusCode.BadRequest, "Email.Invalid");
    }

    [Fact]
    public async Task ChangeEmail_PersistsNewEmail()
    {
        var id = await CreateCustomer();
        var newEmail = UniqueEmail();

        AssertNoContent(await Client.PutAsJsonAsync($"/customers/{id}/email", new { email = newEmail }, Ct));

        Assert.Equal(newEmail, (await Get<CustomerDto>($"/customers/{id}")).Email);
    }

    [Fact]
    public async Task ChangeEmail_ToOtherCustomersEmail_Returns409()
    {
        var takenEmail = UniqueEmail();
        await CreateCustomer(takenEmail);
        var id = await CreateCustomer();

        var response = await Client.PutAsJsonAsync($"/customers/{id}/email", new { email = takenEmail }, Ct);

        await AssertProblem(response, HttpStatusCode.Conflict, "Customer.EmailTaken");
    }

    [Fact]
    public async Task Get_UnknownCustomer_Returns404() =>
        await AssertProblem(await Client.GetAsync($"/customers/{Guid.NewGuid()}", Ct), HttpStatusCode.NotFound, "Customer.NotFound");
}
