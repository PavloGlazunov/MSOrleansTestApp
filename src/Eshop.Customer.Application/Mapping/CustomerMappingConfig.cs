using Eshop.Shared.DTOs;
using Mapster;

namespace Eshop.Customer.Application.Mapping;

public sealed class CustomerMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<Domain.Customer, CustomerDto>()
            .Map(dto => dto.Email, customer => customer.Email.Value);
}
