using FluentAssertions;
using ProjectTaskManagement.Application.Common.Exceptions;
using ProjectTaskManagement.Application.Features.Projects.Commands.CreateProject;
using ProjectTaskManagement.UnitTests.TestHelpers;
using Xunit;

namespace ProjectTaskManagement.UnitTests.Features.Projects;

public class CreateProjectCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateProject_WhenUserAuthenticated()
    {
        await using var db = TestDbContext.Create();
        var handler = new CreateProjectCommandHandler(db, new FakeCurrentUserService(), new FakeCacheService());

        var result = await handler.Handle(new CreateProjectCommand("My Project", "desc"), CancellationToken.None);

        result.Should().NotBeNull();
        result.Name.Should().Be("My Project");
        result.Description.Should().Be("desc");
        db.Projects.Should().ContainSingle(p => p.Name == "My Project" && p.OwnerId == "test-user-1");
    }

    [Fact]
    public async Task Handle_ShouldThrowForbidden_WhenUserNotAuthenticated()
    {
        await using var db = TestDbContext.Create();
        var handler = new CreateProjectCommandHandler(db, new FakeCurrentUserService(userId: null), new FakeCacheService());

        var act = () => handler.Handle(new CreateProjectCommand("X", null), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenAccessException>();
    }
}
