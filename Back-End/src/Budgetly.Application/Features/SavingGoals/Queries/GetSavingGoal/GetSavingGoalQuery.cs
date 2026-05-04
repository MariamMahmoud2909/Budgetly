namespace Budgetly.Application.Features.SavingGoals.Queries.GetSavingGoal
{
    public record GetSavingGoalQuery(Guid Id, string UserId) : IRequest<SavingGoalDto>;
}
