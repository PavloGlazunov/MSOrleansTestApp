using Eshop.Core.Messaging;
using Eshop.Shared.DTOs;

namespace Eshop.Product.Application.Queries;

public sealed record GetProductByIdQuery(Guid Id) : IQuery<ProductDto>;
