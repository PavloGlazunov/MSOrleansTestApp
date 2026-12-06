using Eshop.Core.Results;

namespace Eshop.Core.Messaging;

public interface IRequest<out TResponse>;

public interface ICommand : IRequest<Result>;

public interface ICommand<TResponse> : IRequest<Result<TResponse>> where TResponse : notnull;

public interface IQuery<TResponse> : IRequest<Result<TResponse>> where TResponse : notnull;
