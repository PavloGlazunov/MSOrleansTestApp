using System.Net.Mail;
using Eshop.Core.Results;

namespace Eshop.Customer.Domain;

public sealed record Email
{
    public string Value { get; private init; } = "";

    private Email() { }

    public static Result<Email> Create(string value)
    {
        if (!MailAddress.TryCreate(value, out var address) || address.Address != value.Trim())
        {
            return Error.Validation("Email.Invalid", $"'{value}' is not a valid email address.");
        }

        return new Email { Value = address.Address.ToLowerInvariant() };
    }
}
