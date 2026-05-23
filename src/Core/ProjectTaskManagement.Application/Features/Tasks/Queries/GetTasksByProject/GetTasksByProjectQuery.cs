using MediatR;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Application.Features.Tasks.Dtos;
using ProjectTaskManagement.Domain.Enums;

namespace ProjectTaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;

public record GetTasksByProjectQuery(
    Guid ProjectId,
    int Page = 1,
    int PageSize = 20,
    TaskItemStatus? Status = null,
    TaskPriority? Priority = null
) : IRequest<PagedResult<TaskDto>>;
