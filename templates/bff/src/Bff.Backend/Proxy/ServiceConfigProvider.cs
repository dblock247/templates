using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Transforms;

namespace Bff.Backend.Proxy;

public class ServiceConfigProvider : IProxyConfigProvider
{
    private readonly ILogger<ServiceConfigProvider> _logger;

    private readonly InMemoryConfigProvider _configuration
        = new(Array.Empty<RouteConfig>(), Array.Empty<ClusterConfig>());

    public IProxyConfig GetConfig()
    {
        return _configuration.GetConfig();
    }

    public ServiceConfigProvider(ILogger<ServiceConfigProvider> logger)
    {
        _logger = logger;
    }

    private async Task UpdateConfig()
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
        do
        {
            try
            {
                var routes = new List<RouteConfig>();
                var clusters = new List<ClusterConfig>();

                await foreach ((string name, string host) in GetWebSitesAsync())
                {
                    routes.Add(CreateRoute(name));
                    clusters.Add(CreateCluster(name, host));

                    _configuration.Update(routes, clusters);
                }
            }
            catch (Exception x)
            {
                _logger.LogError(x, "Failed to update Proxy configuration");
            }
        }
        while(await timer.WaitForNextTickAsync());

        static RouteConfig CreateRoute(string name)
        {
            var route = new RouteConfig
            {
                RouteId = name,
                ClusterId = name,
                Match = new RouteMatch { Path = $"/{name}/{{**catch-all}}" },
            };

            route = route.WithTransformPathPrefix($"/{name}");

            return route;
        }

        static ClusterConfig CreateCluster(string name, string host)
        {
            return new ClusterConfig
            {
                ClusterId = name,
                Destinations = new Dictionary<string, DestinationConfig>
                {
                    {"myDestination", new DestinationConfig { Address = host} },
                }
            };
        }
    }

    private async IAsyncEnumerable<(string name, string host)> GetWebSitesAsync()
    {
        yield return ("localhost", "http://localhost:5000");
    }
}