namespace Budgetly.Application.Features.SavingGoals.Commands.CreateSavingGoal
{
    public record CreateSavingGoalCommand(string UserId, CreateSavingGoalDto CreateSavingGoalDto) : IRequest<SavingGoalDto>;
}
