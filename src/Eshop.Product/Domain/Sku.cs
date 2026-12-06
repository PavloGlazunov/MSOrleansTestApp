using Eshop.Core.Results;

namespace Eshop.Product.Domain;

public sealed record Sku
{
    private const int MaxLength = 32;

    public string Value { get; private init; } = "";

    private Sku() { }

    public static Result<Sku> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > MaxLength)
        {
            return Error.Validation("Sku.Invalid", $"SKU is required and must be at most {MaxLength} characters.");
        }

        return new Sku { Value = value.Trim().ToUpperInvariant() };
    }
}
