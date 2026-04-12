using FluentAssertions;
using NetArchTest.Rules;

namespace IamService.ArchitectureTests;

public sealed class NamingConventionTests
{
    [Fact]
    public void CommandHandlers_ShouldResideIn_ApplicationFeaturesNamespace()
    {
        var result = Types.InAssembly(typeof(IamService.Application.DependencyInjection).Assembly)
            .That()
            .HaveNameEndingWith("CommandHandler")
            .Should()
            .ResideInNamespace("IamService.Application.Features")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: $"All CommandHandler classes must reside in IamService.Application.Features. Failing: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void QueryHandlers_ShouldResideIn_ApplicationFeaturesNamespace()
    {
        var result = Types.InAssembly(typeof(IamService.Application.DependencyInjection).Assembly)
            .That()
            .HaveNameEndingWith("QueryHandler")
            .Should()
            .ResideInNamespace("IamService.Application.Features")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: $"All QueryHandler classes must reside in IamService.Application.Features. Failing: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
