namespace Budgetly.Application.Features.SavingGoals.Queries.GetSavingGoal
{
    public class GetSavingGoalQueryHandler : BaseHandler, IRequestHandler<GetSavingGoalQuery, SavingGoalDto>
    {
        public GetSavingGoalQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<SavingGoalDto> Handle(GetSavingGoalQuery request, CancellationToken cancellationToken)
        {
            var entity = await Uow.Repository<SavingGoal>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(SavingGoal), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            return Mapper.Map<SavingGoalDto>(entity);
        }
    }
}
