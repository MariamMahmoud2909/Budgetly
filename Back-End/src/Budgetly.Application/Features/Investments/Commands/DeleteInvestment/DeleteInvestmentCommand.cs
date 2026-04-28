namespace Budgetly.Application.Features.Investments.Commands.DeleteInvestment
{
    public record DeleteInvestmentCommand(Guid Id, string UserId) : IRequest;
}
