namespace Budgetly.Application.Features.PaymentMethods.Commands.CreatePaymentMethod
{
    public record CreatePaymentMethodCommand(string UserId, CreatePaymentMethodDto CreatePaymentMethodDto) : IRequest<PaymentMethodDto>;
}
