namespace Budgetly.Application.Features.Investments.Queries.GetInvestments
{
    public record GetInvestmentsQuery(string UserId) : IRequest<List<InvestmentDto>>;
}
