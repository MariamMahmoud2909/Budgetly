namespace Budgetly.Application.Features.Categories.Queries.GetCategory
{
    public class GetCategoryQueryHandler : IRequestHandler<GetCategoryQuery, CategoryDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetCategoryQueryHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<CategoryDto> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
        {
            var category = await _uow.Repository<Category>().GetByIdAsync(request.Id);

            if (category is null)
                throw new NotFoundException(nameof(Category), request.Id);

            if (category.UserId != request.UserId && !category.IsDefault)
                throw new BadRequestException("You do not have access to this category.");

            return _mapper.Map<CategoryDto>(category);
        }
    }
}
