using Eshop.Core.Domain;
using Eshop.Core.Results;

namespace Eshop.Customer.Domain;

public sealed class Customer : AggregateRoot
{
    public Email Email { get; private set; } = null!;
    public string Name { get; private set; } = "";

    private Customer() { }

    public static Result<Customer> Create(Email email, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return CustomerErrors.NameRequired;
        }

        var customer = new Customer { Id = Guid.NewGuid(), Email = email, Name = name.Trim() };
        customer.Raise(new CustomerRegistered(customer.Id, email.Value));
        return customer;
    }

    public void ChangeEmail(Email email)
    {
        if (email == Email)
        {
            return;
        }

        Email = email;
        Raise(new CustomerEmailChanged(Id, email.Value));
    }
}
