namespace Budgetly.Application.Features.Subscriptions.Commands.UpdateSubscription
{
    public class UpdateSubscriptionCommandHandler : BaseHandler, IRequestHandler<UpdateSubscriptionCommand, SubscriptionDto>
    {
        public UpdateSubscriptionCommandHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) {}

        public async Task<SubscriptionDto> Handle(UpdateSubscriptionCommand request, CancellationToken cancellationToken)
        {
            var entity = await Uow.Repository<Subscription>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(Subscription), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            Mapper.Map(request.Dto, entity);

            Uow.Repository<Subscription>().Update(entity);
            await Uow.CompleteAsync();

            return Mapper.Map<SubscriptionDto>(entity);
        }
    }
}
