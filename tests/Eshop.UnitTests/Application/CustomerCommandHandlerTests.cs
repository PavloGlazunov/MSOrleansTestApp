using Eshop.Customer.Application.CommandHandlers;
using Eshop.Customer.Application.Commands;
using Eshop.Customer.Domain;
using Eshop.UnitTests.Fakes;
using static Eshop.UnitTests.TestData;

namespace Eshop.UnitTests.Application;

public class CustomerCommandHandlerTests
{
    private readonly InMemoryRepository<Customer.Domain.Customer> _customers = new(NewCustomer("taken@example.com"));
    private readonly RecordingEventPublisher _publisher = new();

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsConflict()
    {
        var handler = new RegisterCustomerCommandHandler(_customers, _publisher);

        var result = await handler.Handle(new RegisterCustomerCommand("TAKEN@example.com", "Jane"), TestContext.Current.CancellationToken);

        AssertError(result, "Customer.EmailTaken");
    }

    [Fact]
    public async Task Register_NewEmail_SavesAndPublishesRegistered()
    {
        var handler = new RegisterCustomerCommandHandler(_customers, _publisher);

        var id = Ok(await handler.Handle(new RegisterCustomerCommand("jane@example.com", "Jane"), TestContext.Current.CancellationToken));

        Assert.Equal("jane@example.com", _customers.Items[id].Email.Value);
        Assert.IsType<CustomerRegistered>(Assert.Single(_publisher.Published));
    }
}
