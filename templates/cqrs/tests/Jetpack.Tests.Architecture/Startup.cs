using System;
using System.Threading.Tasks;
using Jetpack.Tests.Architecture;
using Xunit.Sdk;
using Xunit.v3;

[assembly: TestPipelineStartup(typeof(Startup))]
namespace Jetpack.Tests.Architecture;

public class Startup : ITestPipelineStartup
{
    public async ValueTask StartAsync(IMessageSink diagnosticMessageSink)
    {
        throw new NotImplementedException();
    }

    public async ValueTask StopAsync()
    {
        throw new NotImplementedException();
    }
}
