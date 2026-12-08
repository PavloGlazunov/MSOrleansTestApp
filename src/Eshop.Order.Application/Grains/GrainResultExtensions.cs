using Eshop.Core.Results;

namespace Eshop.Order.Application.Grains;

internal static class GrainResultExtensions
{
    /// <summary>Converts a grain outcome (<c>null</c> = success) back to the <see cref="Result"/> union.</summary>
    public static Result ToResult(this Error? error) => error is null ? Result.Ok : error;
}
