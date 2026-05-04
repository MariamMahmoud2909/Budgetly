namespace Budgetly.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandHandler : BaseHandler, IRequestHandler<CreateCategoryCommand, CategoryresponseDto>
    {
        public CreateCategoryCommandHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<CategoryresponseDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = Mapper.Map<Category>(request.CreateCategoryDto);
            category.UserId = request.UserId;

            await Uow.Repository<Category>().AddAsync(category);
            await Uow.CompleteAsync();

            return Mapper.Map<CategoryresponseDto>(category);
        }
    }
}
