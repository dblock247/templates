using System.Reflection;
using Jetpack.Application;
using Jetpack.Domain;
using Jetpack.Infrastructure;
using Jetpack.WebApi;
using Jetpack.Worker;

namespace Jetpack.Tests.Architecture.Abstractions;

public abstract class BaseTest
{
    protected static readonly Assembly DomainAssembly = typeof(IDomainMarker).Assembly;
    protected static readonly Assembly ApplicationAssembly = typeof(IApplicationMarker).Assembly;
    protected static readonly Assembly InfrastructureAssembly = typeof(IInfrastructureMarker).Assembly;
    protected static readonly Assembly ApiAssembly = typeof(IApiMarker).Assembly;
    protected static readonly Assembly WorkerAssembly = typeof(IWorkerMarker).Assembly;
}
