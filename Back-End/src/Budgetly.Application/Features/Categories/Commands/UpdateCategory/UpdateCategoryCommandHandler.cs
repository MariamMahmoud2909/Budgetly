namespace Budgetly.Application.Features.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryCommandHandler : BaseHandler, IRequestHandler<UpdateCategoryCommand, CategoryresponseDto>
    {
        public UpdateCategoryCommandHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) {}

        public async Task<CategoryresponseDto> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await Uow.Repository<Category>().GetByIdAsync(request.Id);

            if (category is null)
                throw new NotFoundException(nameof(Category), request.Id);

            if (category.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this category.");

            Mapper.Map(request.Dto, category);

            Uow.Repository<Category>().Update(category);
            await Uow.CompleteAsync();

            return Mapper.Map<CategoryresponseDto>(category);
        }
    }
}
