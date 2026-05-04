namespace Budgetly.Application.Features.Subscriptions.Queries.GetSubscription
{
    public class GetSubscriptionQueryHandler : BaseHandler, IRequestHandler<GetSubscriptionQuery, SubscriptionDto>
    {
        public GetSubscriptionQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<SubscriptionDto> Handle(GetSubscriptionQuery request, CancellationToken cancellationToken)
        {
            var entity = await Uow.Repository<Budgetly.Domain.Entities.Subscription>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(Subscription), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            return Mapper.Map<SubscriptionDto>(entity);
        }
    }
}
