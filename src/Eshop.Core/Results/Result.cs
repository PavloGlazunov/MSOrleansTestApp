namespace Eshop.Core.Results;

/// <summary>Outcome of an operation without a value. Consume with <c>switch { Error e => ..., Success => ... }</c>.</summary>
public union Result(Success, Error)
{
    public static Result Ok => new Success();
}
