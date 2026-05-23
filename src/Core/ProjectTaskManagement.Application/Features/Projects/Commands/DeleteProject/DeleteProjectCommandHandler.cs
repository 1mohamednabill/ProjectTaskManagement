using MediatR;
using Microsoft.EntityFrameworkCore;
using ProjectTaskManagement.Application.Abstractions.Caching;
using ProjectTaskManagement.Application.Abstractions.Identity;
using ProjectTaskManagement.Application.Abstractions.Persistence;
using ProjectTaskManagement.Application.Common.Exceptions;

namespace ProjectTaskManagement.Application.Features.Projects.Commands.DeleteProject;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly ICacheService _cache;

    public DeleteProjectCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser, ICacheService cache)
    {
        _db = db;
        _currentUser = currentUser;
        _cache = cache;
    }

    public async Task Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_currentUser.UserId))
        {
            throw new ForbiddenAccessException();
        }

        var project = await _db.Projects
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Project), request.Id);

        if (project.OwnerId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("You do not own this project.");
        }

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync(cancellationToken);

        await _cache.RemoveAsync($"projects:{project.Id}", cancellationToken);
        await _cache.RemoveByPrefixAsync($"projects:user:{_currentUser.UserId}", cancellationToken);
        await _cache.RemoveByPrefixAsync($"tasks:project:{project.Id}", cancellationToken);
    }
}
