namespace Budgetly.Application.Features.SavingGoals.Commands.CreateSavingGoal
{
    public class CreateSavingGoalCommandValidator : AbstractValidator<CreateSavingGoalCommand>
    {
        public CreateSavingGoalCommandValidator()
        {
            RuleFor(x => x.CreateSavingGoalDto.Name)
                .NotEmpty().WithMessage("Name is required.");
        }
    }
}
