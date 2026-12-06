using Eshop.Core.Results;

namespace Eshop.Core.Domain;

public sealed record Money
{
    public decimal Amount { get; private init; }
    public string Currency { get; private init; } = "";

    private Money() { }

    public static Result<Money> Create(decimal amount, string currency)
    {
        if (amount < 0)
        {
            return Error.Validation("Money.NegativeAmount", "Amount must not be negative.");
        }

        if (currency is not { Length: 3 } || !currency.All(char.IsAsciiLetter))
        {
            return Error.Validation("Money.InvalidCurrency", "Currency must be a 3-letter ISO code.");
        }

        return new Money { Amount = amount, Currency = currency.ToUpperInvariant() };
    }
}
