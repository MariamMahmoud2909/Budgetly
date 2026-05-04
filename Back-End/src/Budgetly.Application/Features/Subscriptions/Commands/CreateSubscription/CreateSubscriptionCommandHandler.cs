namespace Budgetly.Application.Features.Subscriptions.Commands.CreateSubscription
{
    public class CreateSubscriptionCommandHandler : BaseHandler, IRequestHandler<CreateSubscriptionCommand, SubscriptionDto>
    {
        public CreateSubscriptionCommandHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<SubscriptionDto> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
        {
            var entity = Mapper.Map<Subscription>(request.CreateSubscriptionDto);
            entity.UserId = request.UserId;

            await Uow.Repository<Subscription>().AddAsync(entity);
            await Uow.CompleteAsync();

            return Mapper.Map<SubscriptionDto>(entity);
        }
    }
}
