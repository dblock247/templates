using System.Threading.Tasks;
using Flurl.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jetpack.Infrastructure.Flurl;

internal class AfterCallHandler : IFlurlEventHandler
{
    private readonly ILogger<AfterCallHandler> _logger;
    private readonly IHostEnvironment _environment;

    public AfterCallHandler(ILogger<AfterCallHandler> logger, IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public void Handle(FlurlEventType eventType, FlurlCall call)
    {
    }

    public async Task HandleAsync(FlurlEventType eventType, FlurlCall call)
    {
        if (call.Succeeded)
        {
            _logger.LogDebug("{Status}: {Url}"
                , call.Succeeded ? "Success" : "Failed"
                , call.Request.Url);

            // var body = await call.Response.GetStringAsync();

            // _logger.LogInformation("Response: {Body}", body);
        }

        _logger.LogDebug("Duration: {Duration}", call.Duration);
    }
}
