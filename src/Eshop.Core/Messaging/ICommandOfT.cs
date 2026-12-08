using Eshop.Core.Results;

namespace Eshop.Core.Messaging;

public interface ICommand<TResponse> : IRequest<Result<TResponse>> where TResponse : notnull;
