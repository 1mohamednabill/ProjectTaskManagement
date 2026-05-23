using MediatR;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Application.Features.Projects.Dtos;

namespace ProjectTaskManagement.Application.Features.Projects.Queries.GetProjects;

public record GetProjectsQuery(int Page = 1, int PageSize = 20, string? Search = null) : IRequest<PagedResult<ProjectDto>>;
