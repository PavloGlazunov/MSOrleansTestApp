using Eshop.Core.Results;

namespace Eshop.Core.Messaging;

public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand;
