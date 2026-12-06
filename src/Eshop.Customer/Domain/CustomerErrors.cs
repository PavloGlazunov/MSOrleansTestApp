using Eshop.Core.Results;

namespace Eshop.Customer.Domain;

public static class CustomerErrors
{
    public static readonly Error NameRequired = Error.Validation("Customer.NameRequired", "Customer name is required.");

    public static Error NotFound(Guid id) => Error.NotFound("Customer.NotFound", $"Customer '{id}' was not found.");

    public static Error EmailTaken(Email email) => Error.Conflict("Customer.EmailTaken", $"Email '{email.Value}' is already registered.");
}
