using FluentAssertions;
using NetArchTest.Rules;

namespace Architecture.Tests;

public class ArchitectureTests
{
    private const string DomainNamespace = "Domain";
    private const string ApplicationNamespace = "Application";
    private const string InfrastructureNamespace = "Infrastructure";
    private const string MyAppApiNamespace = "MyAppApi";


    [Fact]
    public void Domain_Should_Not_HaveDependenciesOnOtherProjects()
    {
        // Arrange
        var domainAssembly = typeof(Domain.AssemblyReference).Assembly;
        var otherProjects = new[]
        {
            ApplicationNamespace,
            InfrastructureNamespace,
            MyAppApiNamespace
        };
        // Act
        var result = Types.InAssembly(domainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(otherProjects)
            .GetResult();
        // Assert
        result.IsSuccessful
            .Should()
            .BeTrue();
    }

    [Fact]
    public void Handlers_Should_Have_DependencyOnDomain()
    {
        // Arrange
        var domainAssembly = typeof(Domain.AssemblyReference).Assembly;
        // Act
        var result = Types.InAssembly(domainAssembly)
            .That()
            .HaveNameEndingWith("Handler")
            .Should()
            .HaveDependencyOn(DomainNamespace)
            .GetResult();
        // Assert
        result.IsSuccessful
            .Should()
            .BeTrue();
    }
}

         
