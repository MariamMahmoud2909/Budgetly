namespace Budgetly.Application.Features.Subscriptions.Commands.DeleteSubscription
{
    public class DeleteSubscriptionCommandHandler : IRequestHandler<DeleteSubscriptionCommand>
    {
        private readonly IUnitOfWork _uow;

        public DeleteSubscriptionCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(DeleteSubscriptionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _uow.Repository<Subscription>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(Subscription), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            _uow.Repository<Subscription>().Delete(entity);
            await _uow.CompleteAsync();
        }
    }
}
