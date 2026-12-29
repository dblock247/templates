using ArchUnitNET.Fluent;
using ArchUnitNET.xUnitV3;
using Jetpack.Domain.Common;
using Jetpack.Tests.Architecture.Abstractions;
using Xunit;

namespace Jetpack.Tests.Architecture.Tests;

public class DomainTests : ArchUnitBaseTest
{
    [Fact]
    public void All_Entities_Should_Live_In_The_Domain_Layer()
    {
        ArchRuleDefinition.Classes()
            .That()
            .AreAssignableTo(typeof(BaseEntity)
                , typeof(DeletableEntity)
                , typeof(ExpiringEntity)
                , typeof(ReferenceEntity))
            .Should()
            .ResideInAssembly(DomainAssembly)
            .Check(Architecture);
    }

    [Fact]
    public void Base_Type_Entities_Should_Be_Abstract()
    {
        ArchRuleDefinition.Classes()
            .That()
            .ResideInNamespace("Jetpack.Domain.Common")
            .Should()
            .BeAbstract()
            .Check(Architecture);
    }

    [Fact]
    public void Entities_Should_Inherit_From_A_Base_Type()
    {
        ArchRuleDefinition.Classes()
            .That()
            .ResideInNamespace("Jetpack.Domain.Entities")
            .Should()
            .BeAssignableTo(typeof(BaseEntity)
                , typeof(DeletableEntity)
                , typeof(ExpiringEntity)
                , typeof(ReferenceEntity))
            .Check(Architecture);
    }
}
