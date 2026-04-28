namespace Budgetly.Application.Features.SavingGoals.Commands.CreateSavingGoal
{
    public class CreateSavingGoalCommandHandler : BaseHandler, IRequestHandler<CreateSavingGoalCommand, SavingGoalDto>
    {
        public CreateSavingGoalCommandHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<SavingGoalDto> Handle(CreateSavingGoalCommand request, CancellationToken cancellationToken)
        {
            var entity = Mapper.Map<SavingGoal>(request.CreateSavingGoalDto);
            entity.UserId = request.UserId;

            await Uow.Repository<SavingGoal>().AddAsync(entity);
            await Uow.CompleteAsync();

            return Mapper.Map<SavingGoalDto>(entity);
        }
    }
}
