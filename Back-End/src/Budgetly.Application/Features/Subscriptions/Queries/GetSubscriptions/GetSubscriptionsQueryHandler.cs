namespace Budgetly.Application.Features.Subscriptions.Queries.GetSubscriptions
{
    public class GetSubscriptionsQueryHandler : BaseHandler, IRequestHandler<GetSubscriptionsQuery, List<SubscriptionDto>>
    {
        public GetSubscriptionsQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<List<SubscriptionDto>> Handle(GetSubscriptionsQuery request, CancellationToken cancellationToken)
        {
            var entities = await Uow.Repository<Subscription>().FindAsync(e => e.UserId == request.UserId);
            return Mapper.Map<List<SubscriptionDto>>(entities);
        }
    }
}
