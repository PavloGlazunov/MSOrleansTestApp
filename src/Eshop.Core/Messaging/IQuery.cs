using Eshop.Core.Results;

namespace Eshop.Core.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>> where TResponse : notnull;
