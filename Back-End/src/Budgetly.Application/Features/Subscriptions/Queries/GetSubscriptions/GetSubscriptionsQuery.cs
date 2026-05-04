namespace Budgetly.Application.Features.Subscriptions.Queries.GetSubscriptions
{
    public record GetSubscriptionsQuery(string UserId) : IRequest<List<SubscriptionDto>>;
}
