using MediatR;
using ProjectTaskManagement.Application.Features.Auth.Dtos;

namespace ProjectTaskManagement.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string Email, string UserName, string Password) : IRequest<AuthResponse>;
