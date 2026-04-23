namespace Budgetly.Application.Features.Categories.Queries.GetCategory
{
    public class GetCategoryQueryHandler : BaseHandler, IRequestHandler<GetCategoryQuery, CategoryresponseDto>
    {
        public GetCategoryQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<CategoryresponseDto> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
        {
            var category = await Uow.Repository<Category>().GetByIdAsync(request.Id);

            if (category is null)
                throw new NotFoundException(nameof(Category), request.Id);

            if (category.UserId != request.UserId && !category.IsDefault)
                throw new BadRequestException("You do not have access to this category.");

            return Mapper.Map<CategoryresponseDto>(category);
        }
    }
}
