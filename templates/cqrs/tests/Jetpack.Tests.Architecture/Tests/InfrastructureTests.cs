using ArchUnitNET.Fluent;
using ArchUnitNET.xUnitV3;
using Jetpack.Tests.Architecture.Abstractions;
using Xunit;

namespace Jetpack.Tests.Architecture.Tests;

public class InfrastructureTests : ArchUnitBaseTest
{
    [Fact]
    public void Infrastructure_Classes_Should_Be_Internal()
    {
        ArchRuleDefinition.Classes()
            .That()
            .ResideInAssembly(InfrastructureAssembly)
            .And().AreNotAbstract() // static classes are treated as abstract
            .Should()
            .BeInternal()
            .Check(Architecture);
    }
}
