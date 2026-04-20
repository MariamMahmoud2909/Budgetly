namespace Budgetly.Application.Features.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand>
    {
        private readonly IUnitOfWork _uow;

        public DeleteCategoryCommandHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
        }

        public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _uow.Repository<Category>().GetByIdAsync(request.Id);

            if (category is null)
                throw new NotFoundException(nameof(Category), request.Id);

            if (category.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this category.");

            _uow.Repository<Category>().Delete(category);
            await _uow.CompleteAsync();
        }
    }
}
