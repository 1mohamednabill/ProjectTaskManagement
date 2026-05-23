using MediatR;
using Microsoft.EntityFrameworkCore;
using ProjectTaskManagement.Application.Abstractions.Caching;
using ProjectTaskManagement.Application.Abstractions.Identity;
using ProjectTaskManagement.Application.Abstractions.Persistence;
using ProjectTaskManagement.Application.Common.Exceptions;

namespace ProjectTaskManagement.Application.Features.Tasks.Commands.DeleteTask;

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly ICacheService _cache;

    public DeleteTaskCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser, ICacheService cache)
    {
        _db = db;
        _currentUser = currentUser;
        _cache = cache;
    }

    public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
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

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync(cancellationToken);

        await _cache.RemoveByPrefixAsync($"tasks:project:{task.ProjectId}", cancellationToken);
    }
}
