namespace Budgetly.Application.Features.SavingGoals.Commands.DeleteSavingGoal
{
    public record DeleteSavingGoalCommand(Guid Id, string UserId) : IRequest;
}
