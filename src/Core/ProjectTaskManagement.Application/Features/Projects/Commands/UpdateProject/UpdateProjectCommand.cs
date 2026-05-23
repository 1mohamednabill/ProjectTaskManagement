using MediatR;
using ProjectTaskManagement.Application.Features.Projects.Dtos;

namespace ProjectTaskManagement.Application.Features.Projects.Commands.UpdateProject;

public record UpdateProjectCommand(Guid Id, string Name, string? Description) : IRequest<ProjectDto>;
