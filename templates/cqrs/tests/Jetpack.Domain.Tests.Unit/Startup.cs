using System.Threading.Tasks;
using Jetpack.Domain.Tests.Unit;
using Xunit.Sdk;
using Xunit.v3;

[assembly: TestPipelineStartup(typeof(Startup))]
namespace Jetpack.Domain.Tests.Unit;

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
