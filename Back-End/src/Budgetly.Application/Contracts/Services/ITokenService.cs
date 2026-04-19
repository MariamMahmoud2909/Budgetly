namespace Budgetly.Application.Contracts.Services
{
    public interface ITokenService
    {
        string CreateToken(ApplicationUser user);
    }
}