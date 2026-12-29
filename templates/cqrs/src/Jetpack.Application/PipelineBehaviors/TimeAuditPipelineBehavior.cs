using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Microsoft.Extensions.Logging;

namespace Jetpack.Application.PipelineBehaviors;

public class TimeAuditPipelineBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse> where TMessage : IMessage
{
    private readonly ILogger<TimeAuditPipelineBehavior<TMessage, TResponse>> _logger;

    public TimeAuditPipelineBehavior(ILogger<TimeAuditPipelineBehavior<TMessage, TResponse>> logger)
    {
        _logger = logger;
    }

    public async ValueTask<TResponse> Handle(TMessage message, MessageHandlerDelegate<TMessage, TResponse> next, CancellationToken cancellationToken)
    {
        var startTime = Stopwatch.GetTimestamp();
        var result = await next(message, cancellationToken);
        var delta = Stopwatch.GetElapsedTime(startTime);

        _logger.LogInformation("{Descriptor} running request: {Name} ({Milliseconds}ms)"
            , delta.Milliseconds > 500 ? "Long" : "Finished"
            , typeof(TMessage).Name
            , delta.Milliseconds);

        return result;
    }
}
