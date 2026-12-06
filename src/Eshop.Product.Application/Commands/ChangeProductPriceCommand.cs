using Eshop.Core.Messaging;
using Eshop.Shared.DTOs;

namespace Eshop.Product.Application.Commands;

public sealed record ChangeProductPriceCommand(Guid ProductId, MoneyDto Price) : ICommand;
