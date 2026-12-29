using System.Threading.Tasks;
using Flurl.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jetpack.Infrastructure.Flurl;

internal class RedirectCallHandler : IFlurlEventHandler
{
    private readonly ILogger<RedirectCallHandler> _logger;
    private readonly IHostEnvironment _environment;

    public RedirectCallHandler(ILogger<RedirectCallHandler> logger, IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public void Handle(FlurlEventType eventType, FlurlCall call)
    {
    }

    public Task HandleAsync(FlurlEventType eventType, FlurlCall call)
    {
        if (call.Redirect.Count > 5)
        {
            call.Redirect.Follow = false;
        }
        else
        {
            _logger.LogDebug("Redirection from {FromUrl} to {ToUrl}"
                , call.Request.Url
                , call.Redirect.Url);
            // call.Redirect.ChangeVerbToGet = (call.Response.StatusCode == 301);
            call.Redirect.Follow = true;
        }

        return Task.CompletedTask;
    }
}
