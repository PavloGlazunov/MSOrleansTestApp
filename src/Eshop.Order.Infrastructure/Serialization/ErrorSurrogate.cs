using Eshop.Core.Results;

namespace Eshop.Order.Infrastructure.Serialization;

/// <summary>Lets <see cref="Error"/> cross grain calls without putting Orleans attributes on the shared kernel.</summary>
[GenerateSerializer, Immutable]
public readonly struct ErrorSurrogate(string code, string message, int type)
{
    [Id(0)] public string Code { get; } = code;
    [Id(1)] public string Message { get; } = message;
    [Id(2)] public int Type { get; } = type;
}
