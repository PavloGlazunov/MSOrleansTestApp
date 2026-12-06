using Eshop.Core.Domain;
using Eshop.Core.Results;

namespace Eshop.Product.Domain;

public sealed class Product : AggregateRoot
{
    public string Name { get; private set; } = "";
    public Money Price { get; private set; } = null!;
    public Sku Sku { get; private set; } = null!;

    private Product() { }

    public static Result<Product> Create(string name, Money price, Sku sku)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ProductErrors.NameRequired;
        }

        var product = new Product { Id = Guid.NewGuid(), Name = name.Trim(), Price = price, Sku = sku };
        product.Raise(new ProductCreated(product.Id, sku.Value));
        return product;
    }

    public void ChangePrice(Money price)
    {
        if (price == Price)
        {
            return;
        }

        var oldPrice = Price;
        Price = price;
        Raise(new ProductPriceChanged(Id, oldPrice, price));
    }
}
