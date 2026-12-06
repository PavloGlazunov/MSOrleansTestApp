using Eshop.Core.Results;

namespace Eshop.Product.Domain;

public static class ProductErrors
{
    public static readonly Error NameRequired = Error.Validation("Product.NameRequired", "Product name is required.");

    public static Error NotFound(Guid id) => Error.NotFound("Product.NotFound", $"Product '{id}' was not found.");

    public static Error SkuTaken(Sku sku) => Error.Conflict("Product.SkuTaken", $"SKU '{sku.Value}' is already used.");
}
