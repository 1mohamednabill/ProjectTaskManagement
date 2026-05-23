using FluentAssertions;
using ProjectTaskManagement.Application.Common.Exceptions;
using ProjectTaskManagement.Application.Features.Tasks.Commands.CreateTask;
using ProjectTaskManagement.Domain.Entities;
using ProjectTaskManagement.Domain.Enums;
using ProjectTaskManagement.UnitTests.TestHelpers;
using Xunit;

namespace ProjectTaskManagement.UnitTests.Features.Tasks;

public class CreateTaskCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateTask_WhenProjectOwnedByUser()
    {
        await using var db = TestDbContext.Create();
        var project = new Project { Name = "P", OwnerId = "test-user-1" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var handler = new CreateTaskCommandHandler(db, new FakeCurrentUserService(), new FakeCacheService());
        var result = await handler.Handle(
            new CreateTaskCommand(project.Id, "T1", "desc", DateTime.UtcNow.AddDays(1), TaskPriority.High),
            CancellationToken.None);

        result.Title.Should().Be("T1");
        result.Priority.Should().Be(TaskPriority.High);
        db.Tasks.Should().ContainSingle(t => t.ProjectId == project.Id);
    }

    [Fact]
    public async Task Handle_ShouldThrowForbidden_WhenProjectOwnedByOtherUser()
    {
        await using var db = TestDbContext.Create();
        var project = new Project { Name = "P", OwnerId = "other-user" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var handler = new CreateTaskCommandHandler(db, new FakeCurrentUserService(), new FakeCacheService());
        var act = () => handler.Handle(
            new CreateTaskCommand(project.Id, "T1", null, null, TaskPriority.Medium),
            CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenAccessException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFound_WhenProjectMissing()
    {
        await using var db = TestDbContext.Create();
        var handler = new CreateTaskCommandHandler(db, new FakeCurrentUserService(), new FakeCacheService());

        var act = () => handler.Handle(
            new CreateTaskCommand(Guid.NewGuid(), "T1", null, null, TaskPriority.Medium),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
