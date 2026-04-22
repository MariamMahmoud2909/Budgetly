namespace Budgetly.Application.Features.PaymentMethods.Queries.GetPaymentMethod
{
    public record GetPaymentMethodQuery(string UserId, Guid Id) : IRequest<PaymentMethodResponseDto>;
}