namespace Budgetly.Application.Features.Categories.Queries.GetCategories
{
    public class GetCategoriesQueryHandler : BaseHandler, IRequestHandler<GetCategoriesQuery, List<CategoryresponseDto>>
    {
        public GetCategoriesQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<List<CategoryresponseDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await Uow.Repository<Category>().FindAsync(c => c.UserId == request.UserId || c.IsDefault == true);

            return Mapper.Map<List<CategoryresponseDto>>(categories);
        }
    }
}
