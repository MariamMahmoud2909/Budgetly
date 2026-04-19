namespace Budgetly.Application.Features.Auth.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;

        public LoginCommandHandler(
            UserManager<ApplicationUser> userManager,
            ITokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.LoginDto.Email);
            if (user is null)
                throw new BadRequestException("Invalid email or password.");

            var passwordValid = await _userManager.CheckPasswordAsync(user, request.LoginDto.Password);
            if (!passwordValid)
                throw new BadRequestException("Invalid email or password.");

            var token = _tokenService.CreateToken(user);

            return new AuthResponseDto
            {
                UserId = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                Token = token
            };
        }
    }
}
