using FluentAssertions;
using ProjectTaskManagement.Application.Features.Projects.Commands.CreateProject;
using Xunit;

namespace ProjectTaskManagement.UnitTests.Features.Projects;

public class CreateProjectCommandValidatorTests
{
    private readonly CreateProjectCommandValidator _validator = new();

    [Fact]
    public void Should_HaveError_WhenNameEmpty()
    {
        var result = _validator.Validate(new CreateProjectCommand("", null));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProjectCommand.Name));
    }

    [Fact]
    public void Should_BeValid_WhenNameProvided()
    {
        var result = _validator.Validate(new CreateProjectCommand("My Project", "Optional"));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Should_HaveError_WhenNameTooLong()
    {
        var result = _validator.Validate(new CreateProjectCommand(new string('a', 201), null));
        result.IsValid.Should().BeFalse();
    }
}
