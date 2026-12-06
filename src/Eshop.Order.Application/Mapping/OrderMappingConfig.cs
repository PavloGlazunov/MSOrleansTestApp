using Eshop.Shared.DTOs;
using Mapster;

namespace Eshop.Order.Application.Mapping;

public sealed class OrderMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<Domain.Order, OrderDto>()
            .Map(dto => dto.Status, order => order.Status.ToString());
}
