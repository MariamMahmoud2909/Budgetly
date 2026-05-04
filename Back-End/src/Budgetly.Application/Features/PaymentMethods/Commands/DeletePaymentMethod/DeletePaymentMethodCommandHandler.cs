namespace Budgetly.Application.Features.PaymentMethods.Commands.DeletePaymentMethod
{
    public class DeletePaymentMethodCommandHandler : IRequestHandler<DeletePaymentMethodCommand>
    {
        private readonly IUnitOfWork _uow;

        public DeletePaymentMethodCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(DeletePaymentMethodCommand request, CancellationToken cancellationToken)
        {
            var entity = await _uow.Repository<PaymentMethod>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(PaymentMethod), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            _uow.Repository<PaymentMethod>().Delete(entity);
            await _uow.CompleteAsync();
        }
    }
}
