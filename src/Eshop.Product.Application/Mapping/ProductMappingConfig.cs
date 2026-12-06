using Eshop.Shared.DTOs;
using Mapster;

namespace Eshop.Product.Application.Mapping;

public sealed class ProductMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<Domain.Product, ProductDto>()
            .Map(dto => dto.Sku, product => product.Sku.Value);
}
