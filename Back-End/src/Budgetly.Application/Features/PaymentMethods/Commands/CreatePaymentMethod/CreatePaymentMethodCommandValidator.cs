namespace Budgetly.Application.Features.PaymentMethods.Commands.CreatePaymentMethod
{
    public class CreatePaymentMethodCommandValidator : AbstractValidator<CreatePaymentMethodCommand>
    {
        public CreatePaymentMethodCommandValidator()
        {
            RuleFor(x => x.CreatePaymentMethodDto.Name)
                .NotEmpty().WithMessage("Name is required.");
        }
    }
}
