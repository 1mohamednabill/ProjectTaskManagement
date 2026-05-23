using MediatR;
using ProjectTaskManagement.Application.Abstractions.Identity;
using ProjectTaskManagement.Application.Features.Auth.Dtos;

namespace ProjectTaskManagement.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IIdentityService _identityService;

    public RegisterCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
        => _identityService.RegisterAsync(request.Email, request.UserName, request.Password, cancellationToken);
}
