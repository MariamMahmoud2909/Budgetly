namespace Budgetly.Application.Features.Auth.Commands.Register
{
    public record RegisterCommand(RegisterDto RegisterDto) : IRequest<AuthResponseDto>;
}