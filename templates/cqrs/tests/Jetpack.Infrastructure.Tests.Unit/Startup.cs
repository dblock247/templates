using System.Threading.Tasks;
using Jetpack.Infrastructure.Tests.Unit;
using Xunit.Sdk;
using Xunit.v3;

[assembly: TestPipelineStartup(typeof(Startup))]
namespace Jetpack.Infrastructure.Tests.Unit;

public class Startup : ITestPipelineStartup
{
    public ValueTask StartAsync(IMessageSink diagnosticMessageSink)
    {
        return ValueTask.CompletedTask;
    }

    public ValueTask StopAsync()
    {
        return ValueTask.CompletedTask;
    }
}
