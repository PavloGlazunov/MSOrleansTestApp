using System.Diagnostics.CodeAnalysis;

namespace Eshop.Core.Results;

public readonly record struct Success;

/// <summary>Outcome of an operation without a value. Consume with <c>switch { Error e => ..., Success => ... }</c>.</summary>
public union Result(Success, Error)
{
    public static Result Ok => new Success();
}

/// <summary>Outcome of an operation with a value. Values and errors convert implicitly.</summary>
public union Result<T>(T, Error) where T : notnull
{
    /// <summary>Early-return helper: <c>if (Create(...).IsError(out var error, out var value)) return error;</c></summary>
    public bool IsError([NotNullWhen(true)] out Error? error, [MaybeNullWhen(true)] out T value)
    {
        switch (Value)
        {
            case Error e:
                (error, value) = (e, default);
                return true;
            case T v:
                (error, value) = (null, v);
                return false;
            default:
                throw new InvalidOperationException("Result is uninitialized.");
        }
    }
}
