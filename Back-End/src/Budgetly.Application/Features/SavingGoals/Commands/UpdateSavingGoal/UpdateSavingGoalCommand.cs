namespace Budgetly.Application.Features.SavingGoals.Commands.UpdateSavingGoal
{
    public record UpdateSavingGoalCommand(string UserId, Guid Id, CreateSavingGoalDto Dto) : IRequest<SavingGoalDto>;
}
