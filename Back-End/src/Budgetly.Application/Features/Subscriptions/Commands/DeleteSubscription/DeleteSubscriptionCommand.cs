namespace Budgetly.Application.Features.Subscriptions.Commands.DeleteSubscription
{
    public record DeleteSubscriptionCommand(Guid Id, string UserId) : IRequest;
}
