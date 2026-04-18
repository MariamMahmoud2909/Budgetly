namespace Budgetly.Application.Features.Auth.Commands.Register
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.RegisterDto.FirstName)
                .NotEmpty().WithMessage("First name is required");

            RuleFor(x => x.RegisterDto.LastName)
                .NotEmpty().WithMessage("Last name is required");

            RuleFor(x => x.RegisterDto.Email)
                .NotEmpty()
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.RegisterDto.Password)
                .NotEmpty()
                .MinimumLength(6).WithMessage("Password must be at least 6 characters");

            RuleFor(x => x.RegisterDto.ConfirmPassword)
                .Equal(x => x.RegisterDto.Password)
                .WithMessage("Passwords do not match");

            RuleFor(x => x.RegisterDto.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required");
        }
    }
}
