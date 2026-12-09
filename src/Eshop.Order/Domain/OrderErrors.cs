using Eshop.Core.Results;

namespace Eshop.Order.Domain;

public static class OrderErrors
{
    public static readonly Error InvalidQuantity = Error.Validation("Order.InvalidQuantity", "Quantity must be positive.");

    public static readonly Error Empty = Error.Conflict("Order.Empty", "Cannot confirm an order without items.");

    public static readonly Error AlreadyCancelled = Error.Conflict("Order.AlreadyCancelled", "Order is already cancelled.");

    public static Error NotFound(Guid id) => Error.NotFound("Order.NotFound", $"Order '{id}' was not found.");

    public static Error AlreadyExists(Guid id) => Error.Conflict("Order.AlreadyExists", $"Order '{id}' already exists.");

    public static Error NotDraft(OrderStatus status) =>
        Error.Conflict("Order.NotDraft", $"Order is {status}; only draft orders can be changed.");

    public static Error CurrencyMismatch(string orderCurrency, string itemCurrency) =>
        Error.Conflict("Order.CurrencyMismatch", $"Order is in {orderCurrency}, item is in {itemCurrency}.");

    public static Error ItemNotFound(Guid productId) =>
        Error.NotFound("Order.ItemNotFound", $"Order has no item for product '{productId}'.");
}
