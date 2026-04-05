namespace Budgetly.Application.Features.Auth.Commands.Login
{
    public record LoginCommand(LoginDto LoginDto) : IRequest<AuthResponseDto>;
}
