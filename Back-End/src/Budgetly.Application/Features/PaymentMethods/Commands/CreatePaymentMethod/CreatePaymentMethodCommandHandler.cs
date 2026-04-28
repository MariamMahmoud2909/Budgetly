namespace Budgetly.Application.Features.PaymentMethods.Commands.CreatePaymentMethod
{
    public class CreatePaymentMethodCommandHandler : BaseHandler, IRequestHandler<CreatePaymentMethodCommand, PaymentMethodDto>
    {
        public CreatePaymentMethodCommandHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<PaymentMethodDto> Handle(CreatePaymentMethodCommand request, CancellationToken cancellationToken)
        {
            var entity = Mapper.Map<PaymentMethod>(request.CreatePaymentMethodDto);
            entity.UserId = request.UserId;

            await Uow.Repository<PaymentMethod>().AddAsync(entity);
            await Uow.CompleteAsync();

            return Mapper.Map<PaymentMethodDto>(entity);
        }
    }
}
