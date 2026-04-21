namespace Budgetly.Application.Features.Categories.Commands.UpdateCategory
{
    public record UpdateCategoryCommand(string UserId, Guid Id, CreateCategoryDto Dto) : IRequest<CategoryDto>;
}
