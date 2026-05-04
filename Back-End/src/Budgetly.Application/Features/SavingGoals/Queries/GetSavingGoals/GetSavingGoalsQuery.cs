namespace Budgetly.Application.Features.SavingGoals.Queries.GetSavingGoals
{
    public record GetSavingGoalsQuery(string UserId) : IRequest<List<SavingGoalDto>>;
}
