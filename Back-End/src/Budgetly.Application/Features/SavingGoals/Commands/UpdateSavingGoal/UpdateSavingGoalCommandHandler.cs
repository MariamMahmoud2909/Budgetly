namespace Budgetly.Application.Features.SavingGoals.Commands.UpdateSavingGoal
{
    public class UpdateSavingGoalCommandHandler : BaseHandler, IRequestHandler<UpdateSavingGoalCommand, SavingGoalDto>
    {
        public UpdateSavingGoalCommandHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) {}

        public async Task<SavingGoalDto> Handle(UpdateSavingGoalCommand request, CancellationToken cancellationToken)
        {
            var entity = await Uow.Repository<SavingGoal>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(SavingGoal), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            Mapper.Map(request.Dto, entity);

            Uow.Repository<SavingGoal>().Update(entity);
            await Uow.CompleteAsync();

            return Mapper.Map<SavingGoalDto>(entity);
        }
    }
}
