namespace Budgetly.Application.Features.SavingGoals.Queries.GetSavingGoals
{
    public class GetSavingGoalsQueryHandler : BaseHandler, IRequestHandler<GetSavingGoalsQuery, List<SavingGoalDto>>
    {
        public GetSavingGoalsQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<List<SavingGoalDto>> Handle(GetSavingGoalsQuery request, CancellationToken cancellationToken)
        {
            var entities = await Uow.Repository<SavingGoal>().FindAsync(e => e.UserId == request.UserId);
            return Mapper.Map<List<SavingGoalDto>>(entities);
        }
    }
}
