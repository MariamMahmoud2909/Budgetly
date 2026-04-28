namespace Budgetly.Application.Features.Subscriptions.Commands.CreateSubscription
{
    public class CreateSubscriptionCommandValidator : AbstractValidator<CreateSubscriptionCommand>
    {
        public CreateSubscriptionCommandValidator()
        {
            RuleFor(x => x.CreateSubscriptionDto.Name)
                .NotEmpty().WithMessage("Name is required.");
        }
    }
}
