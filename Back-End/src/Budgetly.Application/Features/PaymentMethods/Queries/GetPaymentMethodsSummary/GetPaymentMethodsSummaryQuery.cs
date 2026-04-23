namespace Budgetly.Application.Features.PaymentMethods.Queries.GetPaymentMethodsSummary
{
    public record GetPaymentMethodsSummaryQuery(string UserId) : IRequest<List<PaymentMethodSummaryDto>>;
}
