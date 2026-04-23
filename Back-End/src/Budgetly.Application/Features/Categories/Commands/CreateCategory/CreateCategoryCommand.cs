namespace Budgetly.Application.Features.Categories.Commands.CreateCategory
{
    public record CreateCategoryCommand(string UserId, CategoryDto CreateCategoryDto) : IRequest<CategoryresponseDto>;
}
