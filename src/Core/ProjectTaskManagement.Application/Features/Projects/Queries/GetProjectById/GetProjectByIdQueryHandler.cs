using MediatR;
using Microsoft.EntityFrameworkCore;
using ProjectTaskManagement.Application.Abstractions.Caching;
using ProjectTaskManagement.Application.Abstractions.Identity;
using ProjectTaskManagement.Application.Abstractions.Persistence;
using ProjectTaskManagement.Application.Common.Exceptions;
using ProjectTaskManagement.Application.Features.Projects.Dtos;

namespace ProjectTaskManagement.Application.Features.Projects.Queries.GetProjectById;

public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly ICacheService _cache;

    public GetProjectByIdQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser, ICacheService cache)
    {
        _db = db;
        _currentUser = currentUser;
        _cache = cache;
    }

    public async Task<ProjectDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_currentUser.UserId))
        {
            throw new ForbiddenAccessException();
        }

        var cacheKey = $"projects:{request.Id}:user:{_currentUser.UserId}";
        var cached = await _cache.GetAsync<ProjectDto>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var dto = await _db.Projects
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new
            {
                Project = p,
                TaskCount = p.Tasks.Count
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Project), request.Id);

        if (dto.Project.OwnerId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("You do not own this project.");
        }

        var result = ProjectDto.FromEntity(dto.Project, dto.TaskCount);
        await _cache.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), cancellationToken);
        return result;
    }
}
