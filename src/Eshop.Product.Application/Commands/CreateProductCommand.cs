using Eshop.Core.Messaging;
using Eshop.Shared.DTOs;

namespace Eshop.Product.Application.Commands;

public sealed record CreateProductCommand(string Name, MoneyDto Price, string Sku) : ICommand<Guid>;
