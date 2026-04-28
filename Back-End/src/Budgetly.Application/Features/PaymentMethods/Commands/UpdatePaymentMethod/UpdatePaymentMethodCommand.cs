namespace Budgetly.Application.Features.PaymentMethods.Commands.UpdatePaymentMethod
{
    public record UpdatePaymentMethodCommand(string UserId, Guid Id, CreatePaymentMethodDto Dto) : IRequest<PaymentMethodDto>;
}
