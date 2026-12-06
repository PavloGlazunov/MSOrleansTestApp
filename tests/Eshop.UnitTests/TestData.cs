using Eshop.Core.Domain;
using Eshop.Core.Results;
using Eshop.Customer.Domain;
using Eshop.Product.Domain;

namespace Eshop.UnitTests;

/// <summary>Builders for valid domain objects; unwrap results that must succeed.</summary>
internal static class TestData
{
    public static T Ok<T>(Result<T> result) where T : notnull => Assert.IsType<T>(result.Value);

    public static Error AssertError(Result result, string code) => AssertCode(result.Value, code);

    public static Error AssertError<T>(Result<T> result, string code) where T : notnull => AssertCode(result.Value, code);

    public static void AssertSuccess(Result result) => Assert.IsType<Success>(result.Value);

    public static Money Usd(decimal amount) => Ok(Money.Create(amount, "USD"));

    public static Customer.Domain.Customer NewCustomer(string email = "john@example.com") =>
        Ok(Eshop.Customer.Domain.Customer.Create(Ok(Email.Create(email)), "John"));

    public static Product.Domain.Product NewProduct(decimal price = 10m, string sku = "SKU-1") =>
        Ok(Eshop.Product.Domain.Product.Create("Widget", Usd(price), Ok(Sku.Create(sku))));

    private static Error AssertCode(object? value, string code)
    {
        var error = Assert.IsType<Error>(value);
        Assert.Equal(code, error.Code);
        return error;
    }
}
