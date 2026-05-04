namespace Budgetly.Application.Features.Investments.Commands.UpdateInvestment
{
    public record UpdateInvestmentCommand(string UserId, Guid Id, CreateInvestmentDto Dto) : IRequest<InvestmentDto>;
}
