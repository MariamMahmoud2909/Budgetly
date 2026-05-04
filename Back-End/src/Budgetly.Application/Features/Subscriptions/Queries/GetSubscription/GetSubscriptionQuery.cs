namespace Budgetly.Application.Features.Subscriptions.Queries.GetSubscription
{
    public record GetSubscriptionQuery(Guid Id, string UserId) : IRequest<SubscriptionDto>;
}
