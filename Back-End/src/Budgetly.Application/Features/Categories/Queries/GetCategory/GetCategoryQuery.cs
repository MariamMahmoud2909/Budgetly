namespace Budgetly.Application.Features.Categories.Queries.GetCategory
{
    public record GetCategoryQuery(Guid Id, string UserId) : IRequest<CategoryresponseDto>;
}
