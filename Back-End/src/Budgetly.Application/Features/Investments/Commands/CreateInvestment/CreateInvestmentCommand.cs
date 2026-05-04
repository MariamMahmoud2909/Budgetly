namespace Budgetly.Application.Features.Investments.Commands.CreateInvestment
{
    public record CreateInvestmentCommand(string UserId, CreateInvestmentDto CreateInvestmentDto) : IRequest<InvestmentDto>;
}
