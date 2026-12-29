using Flurl.Http;

namespace Bff.Backend.Flurl;

internal class ErrorCallHandler : IFlurlEventHandler
{
    private readonly ILogger<ErrorCallHandler> _logger;
    private readonly IHostEnvironment _environment;

    public ErrorCallHandler(ILogger<ErrorCallHandler> logger, IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public void Handle(FlurlEventType eventType, FlurlCall call)
    {
    }

    public async Task HandleAsync(FlurlEventType eventType, FlurlCall call)
    {
        if (call.Exception is FlurlHttpException error)
        {
            var body = await error.GetResponseStringAsync();
            _logger.LogError("Flurl Error Body: {body}", body);
            // call.ExceptionHandled = true;
            return;
        }

        _logger.LogError("Flurl Error: {error}", call.Exception);
    }
}

