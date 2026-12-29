using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.Loader;

namespace Jetpack.Tests.Architecture.Abstractions;

public abstract class ArchUnitBaseTest : BaseTest
{
    protected static readonly ArchUnitNET.Domain.Architecture Architecture = new ArchLoader()
        .LoadAssemblies(DomainAssembly
            , ApiAssembly
            , InfrastructureAssembly
            , ApiAssembly
            , WorkerAssembly)
        .Build();

    protected static readonly IObjectProvider<IType> DomainLayer =
        ArchRuleDefinition.Types().That().ResideInAssembly(DomainAssembly).As("Domain Layer");


    protected static readonly IObjectProvider<IType> ApplicationLayer =
        ArchRuleDefinition.Types().That().ResideInAssembly(ApplicationAssembly).As("Application Layer");

    protected static readonly IObjectProvider<IType> InfrastructureLayer =
        ArchRuleDefinition.Types().That().ResideInAssembly(InfrastructureAssembly).As("Infrastructure Layer");

    protected static readonly IObjectProvider<IType> ApiLayer =
        ArchRuleDefinition.Types().That().ResideInAssembly(ApiAssembly).As("Api Layer");

    protected static readonly IObjectProvider<IType> WorkerLayer =
        ArchRuleDefinition.Types().That().ResideInAssembly(WorkerAssembly).As("Worker Layer");
}
