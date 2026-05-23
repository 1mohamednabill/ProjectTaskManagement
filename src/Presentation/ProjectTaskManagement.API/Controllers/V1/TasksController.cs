using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTaskManagement.Application.Features.Tasks.Commands.CreateTask;
using ProjectTaskManagement.Application.Features.Tasks.Commands.DeleteTask;
using ProjectTaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;
using ProjectTaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;
using ProjectTaskManagement.Domain.Enums;

namespace ProjectTaskManagement.API.Controllers.V1;

[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/tasks")]
public class TasksController : BaseApiController
{
    [HttpGet("by-project/{projectId:guid}")]
    public async Task<IActionResult> GetByProject(
        Guid projectId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] TaskItemStatus? status = null,
        [FromQuery] TaskPriority? priority = null,
        CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetTasksByProjectQuery(projectId, page, pageSize, status, priority), ct);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskCommand command, CancellationToken ct)
    {
        var result = await Mediator.Send(command, ct);
        return OkResponse(result, "Task created.");
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTaskStatusRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new UpdateTaskStatusCommand(id, request.Status), ct);
        return OkResponse(result, "Task status updated.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Mediator.Send(new DeleteTaskCommand(id), ct);
        return NoContent();
    }
}

public record UpdateTaskStatusRequest(TaskItemStatus Status);
