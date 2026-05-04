namespace Budgetly.Application.Features.Subscriptions.Commands.CreateSubscription
{
    public record CreateSubscriptionCommand(string UserId, CreateSubscriptionDto CreateSubscriptionDto) : IRequest<SubscriptionDto>;
}
