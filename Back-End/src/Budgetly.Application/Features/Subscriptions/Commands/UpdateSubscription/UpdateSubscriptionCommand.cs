namespace Budgetly.Application.Features.Subscriptions.Commands.UpdateSubscription
{
    public record UpdateSubscriptionCommand(string UserId, Guid Id, CreateSubscriptionDto Dto) : IRequest<SubscriptionDto>;
}
