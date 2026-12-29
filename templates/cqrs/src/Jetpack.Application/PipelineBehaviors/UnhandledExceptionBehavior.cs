using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Microsoft.Extensions.Logging;

namespace Jetpack.Application.PipelineBehaviors;

public class UnhandledExceptionBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse> where TMessage : IMessage
{
    private readonly ILogger<UnhandledExceptionBehavior<TMessage, TResponse>> _logger;

    public UnhandledExceptionBehavior(ILogger<UnhandledExceptionBehavior<TMessage, TResponse>> logger)
    {
        _logger = logger;
    }

    public async ValueTask<TResponse> Handle(TMessage message, MessageHandlerDelegate<TMessage, TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next(message, cancellationToken);
        }
        catch (Exception x)
        {
            _logger.LogError(x, "Unhandled Exception for Request {Name} {@Request}",
                typeof(TMessage).FullName, message);

            throw;
        }
    }
}
