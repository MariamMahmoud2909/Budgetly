namespace Budgetly.Application.Features.Categories.Commands.DeleteCategory
{
    public record DeleteCategoryCommand(Guid Id, string UserId) : IRequest;
}
