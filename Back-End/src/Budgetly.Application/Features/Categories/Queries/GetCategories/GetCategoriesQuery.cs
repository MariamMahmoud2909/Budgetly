namespace Budgetly.Application.Features.Categories.Queries.GetCategories
{
    public record GetCategoriesQuery(string UserId) : IRequest<List<CategoryresponseDto>>;
}
