using MediatR;
using Microsoft.EntityFrameworkCore;
using ProjectTaskManagement.Application.Abstractions.Caching;
using ProjectTaskManagement.Application.Abstractions.Identity;
using ProjectTaskManagement.Application.Abstractions.Persistence;
using ProjectTaskManagement.Application.Common.Exceptions;
using ProjectTaskManagement.Application.Features.Tasks.Dtos;

namespace ProjectTaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, TaskDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly ICacheService _cache;

    public UpdateTaskStatusCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser, ICacheService cache)
    {
        _db = db;
        _currentUser = currentUser;
        _cache = cache;
    }

    public async Task<TaskDto> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_currentUser.UserId))
        {
            throw new ForbiddenAccessException();
        }

        var task = await _db.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.TaskItem), request.Id);

        if (task.Project.OwnerId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("You do not own this task's project.");
        }

        task.Status = request.Status;
        task.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        await _cache.RemoveByPrefixAsync($"tasks:project:{task.ProjectId}", cancellationToken);

        return TaskDto.FromEntity(task);
    }
}
