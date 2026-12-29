using System.Threading.Tasks;
using Flurl.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jetpack.Infrastructure.Flurl;

internal class BeforeCallHandler : IFlurlEventHandler
{
    private readonly ILogger<BeforeCallHandler> _logger;
    private readonly IHostEnvironment _environment;

    public BeforeCallHandler(ILogger<BeforeCallHandler> logger, IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public void Handle(FlurlEventType eventType, FlurlCall call)
    {
    }

    public Task HandleAsync(FlurlEventType eventType, FlurlCall call)
    {
        _logger.LogDebug("Request Url: {Url}", call.Request.Url);
        _logger.LogTrace("Request Headers: {Url}", call.Request.Headers);
        _logger.LogTrace("Request Body: {Body}", call.RequestBody);

        return Task.CompletedTask;
    }
}
