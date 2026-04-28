namespace Budgetly.Application.Features.PaymentMethods.Commands.DeletePaymentMethod
{
    public record DeletePaymentMethodCommand(Guid Id, string UserId) : IRequest;
}
