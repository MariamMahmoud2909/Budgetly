using FluentValidation;

namespace Budgetly.Application.Features.Investments.Commands.CreateInvestment
{
    public class CreateInvestmentCommandValidator : AbstractValidator<CreateInvestmentCommand>
    {
        public CreateInvestmentCommandValidator()
        {
            RuleFor(x => x.CreateInvestmentDto.Name)
                .NotEmpty().WithMessage("Name is required.");
        }
    }
}
