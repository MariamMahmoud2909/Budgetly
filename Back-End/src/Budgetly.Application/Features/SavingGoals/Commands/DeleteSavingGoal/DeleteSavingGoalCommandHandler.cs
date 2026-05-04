namespace Budgetly.Application.Features.SavingGoals.Commands.DeleteSavingGoal
{
    public class DeleteSavingGoalCommandHandler : IRequestHandler<DeleteSavingGoalCommand>
    {
        private readonly IUnitOfWork _uow;

        public DeleteSavingGoalCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(DeleteSavingGoalCommand request, CancellationToken cancellationToken)
        {
            var entity = await _uow.Repository<SavingGoal>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(SavingGoal), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            _uow.Repository<SavingGoal>().Delete(entity);
            await _uow.CompleteAsync();
        }
    }
}
