using Eshop.Core.Domain;
using Eshop.Customer.Domain;
using Eshop.Product.Domain;
using static Eshop.UnitTests.TestData;

namespace Eshop.UnitTests.Domain;

public class ValueObjectTests
{
    [Fact]
    public void Money_NormalizesCurrency_AndHasValueEquality()
    {
        var money = Ok(Money.Create(5, "usd"));

        Assert.Equal("USD", money.Currency);
        Assert.Equal(Usd(5), money);
    }

    [Fact]
    public void Money_NegativeAmount_ReturnsValidationError() =>
        AssertError(Money.Create(-1, "USD"), "Money.NegativeAmount");

    [Theory]
    [InlineData("")]
    [InlineData("US")]
    [InlineData("U5D")]
    public void Money_InvalidCurrency_ReturnsValidationError(string currency) =>
        AssertError(Money.Create(1, currency), "Money.InvalidCurrency");

    [Fact]
    public void Sku_IsTrimmedAndUpperCased() =>
        Assert.Equal("AB-1", Ok(Sku.Create("  ab-1 ")).Value);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("123456789012345678901234567890123")]
    public void Sku_Invalid_ReturnsValidationError(string value) =>
        AssertError(Sku.Create(value), "Sku.Invalid");

    [Fact]
    public void Email_IsLowerCased() =>
        Assert.Equal("john@example.com", Ok(Email.Create("John@Example.com")).Value);

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("John <john@example.com>")]
    public void Email_Invalid_ReturnsValidationError(string value) =>
        AssertError(Email.Create(value), "Email.Invalid");

    [Fact]
    public void Customer_BlankName_ReturnsValidationError() =>
        AssertError(Eshop.Customer.Domain.Customer.Create(Ok(Email.Create("a@b.com")), " "), "Customer.NameRequired");

    [Fact]
    public void Product_ChangePrice_RaisesEventOnlyWhenPriceDiffers()
    {
        var product = NewProduct(price: 10m);
        product.DequeueEvents();

        product.ChangePrice(Usd(10m));
        Assert.Empty(product.DequeueEvents());

        product.ChangePrice(Usd(12m));
        var changed = Assert.IsType<ProductPriceChanged>(Assert.Single(product.DequeueEvents()));
        Assert.Equal(Usd(10m), changed.OldPrice);
    }
}
