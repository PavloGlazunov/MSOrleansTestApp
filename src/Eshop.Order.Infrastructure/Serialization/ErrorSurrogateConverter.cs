using Eshop.Core.Results;

namespace Eshop.Order.Infrastructure.Serialization;

[RegisterConverter]
public sealed class ErrorSurrogateConverter : IConverter<Error, ErrorSurrogate>
{
    public Error ConvertFromSurrogate(in ErrorSurrogate surrogate) =>
        new(surrogate.Code, surrogate.Message, (ErrorType)surrogate.Type);

    public ErrorSurrogate ConvertToSurrogate(in Error value) =>
        new(value.Code, value.Message, (int)value.Type);
}
