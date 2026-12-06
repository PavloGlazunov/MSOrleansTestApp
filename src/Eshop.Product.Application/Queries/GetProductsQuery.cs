using Eshop.Core.Messaging;
using Eshop.Shared.DTOs;

namespace Eshop.Product.Application.Queries;

public sealed record GetProductsQuery : IQuery<IReadOnlyList<ProductDto>>;
