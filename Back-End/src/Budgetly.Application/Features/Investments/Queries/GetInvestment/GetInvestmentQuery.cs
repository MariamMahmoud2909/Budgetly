namespace Budgetly.Application.Features.Investments.Queries.GetInvestment
{
    public record GetInvestmentQuery(Guid Id, string UserId) : IRequest<InvestmentDto>;
}
