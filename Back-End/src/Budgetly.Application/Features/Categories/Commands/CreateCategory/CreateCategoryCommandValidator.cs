namespace Budgetly.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(x => x.CreateCategoryDto.Name)
                .NotEmpty().WithMessage("Invalid Name.");

            RuleFor(x => x.CreateCategoryDto.Icon)
                .NotEmpty().WithMessage("Must be an Emoji.");

            RuleFor(x => x.CreateCategoryDto.Color)
                .NotEmpty().WithMessage("Must label the category with a color");
        }
    }
}
