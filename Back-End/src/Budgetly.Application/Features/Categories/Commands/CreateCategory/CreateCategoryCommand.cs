namespace Budgetly.Application.Features.Categories.Commands.CreateCategory
{
    public record CreateCategoryCommand(string UserId, CreateCategoryDto CreateCategoryDto) : IRequest<CategoryDto>;
}
