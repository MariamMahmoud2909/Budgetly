namespace Budgetly.Application.Features.PaymentMethods.Commands.UpdatePaymentMethod
{
    public class UpdatePaymentMethodCommandHandler : BaseHandler, IRequestHandler<UpdatePaymentMethodCommand, PaymentMethodDto>
    {
        public UpdatePaymentMethodCommandHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) {}

        public async Task<PaymentMethodDto> Handle(UpdatePaymentMethodCommand request, CancellationToken cancellationToken)
        {
            var entity = await Uow.Repository<PaymentMethod>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(PaymentMethod), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            Mapper.Map(request.Dto, entity);

            Uow.Repository<PaymentMethod>().Update(entity);
            await Uow.CompleteAsync();

            return Mapper.Map<PaymentMethodDto>(entity);
        }
    }
}
