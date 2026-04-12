using FluentAssertions;
using NetArchTest.Rules;

namespace IamService.ArchitectureTests;

public sealed class DomainPurityTests
{
    [Fact]
    public void Domain_ShouldNotDependOn_EntityFrameworkCore()
    {
        var result = Types.InAssembly(typeof(IamService.Domain.Common.IDomainEvent).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: $"Domain must not depend on EF Core. Failing types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Domain_ShouldNotDependOn_MassTransit()
    {
        var result = Types.InAssembly(typeof(IamService.Domain.Common.IDomainEvent).Assembly)
            .ShouldNot()
            .HaveDependencyOn("MassTransit")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: $"Domain must not depend on MassTransit. Failing types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Domain_ShouldNotDependOn_MediatR()
    {
        var result = Types.InAssembly(typeof(IamService.Domain.Common.IDomainEvent).Assembly)
            .ShouldNot()
            .HaveDependencyOn("MediatR")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: $"Domain must not depend on MediatR. Failing types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
