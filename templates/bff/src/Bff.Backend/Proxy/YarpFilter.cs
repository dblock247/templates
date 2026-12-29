using Yarp.ReverseProxy.Configuration;

namespace Bff.Backend.Proxy;

public class YarpFilter : IProxyConfigFilter
{
    private readonly ILogger<YarpFilter> _logger;

    public YarpFilter(ILogger<YarpFilter> logger)
    {
        _logger = logger;
    }

    public async ValueTask<ClusterConfig> ConfigureClusterAsync(ClusterConfig cluster, CancellationToken cancel)
    {
        return cluster;
    }

    public async ValueTask<RouteConfig> ConfigureRouteAsync(RouteConfig route, ClusterConfig? cluster, CancellationToken cancel)
    {
        _logger.LogInformation("Route: {Route}", route.Match.Path);;
        return route;
    }
}
