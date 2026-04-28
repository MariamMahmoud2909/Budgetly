namespace Budgetly.Application.Features.PaymentMethods.Queries.GetPaymentMethod
{
    public record GetPaymentMethodQuery(Guid Id, string UserId) : IRequest<PaymentMethodDto>;
}
