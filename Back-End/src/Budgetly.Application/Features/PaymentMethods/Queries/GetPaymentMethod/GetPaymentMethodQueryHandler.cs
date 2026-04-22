namespace Budgetly.Application.Features.PaymentMethods.Queries.GetPaymentMethod
{
    public class GetPaymentMethodQueryHandler : BaseHandler, IRequestHandler<GetPaymentMethodQuery, PaymentMethodResponseDto>
    {
        public GetPaymentMethodQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<PaymentMethodResponseDto> Handle(GetPaymentMethodQuery request, CancellationToken cancellationToken)
        {
            var paymentMethod = await Uow.Repository<PaymentMethod>().GetByIdAsync(request.Id);

            if (paymentMethod is null)
                throw new NotFoundException(nameof(PaymentMethod), request.Id);

            if (paymentMethod.UserId != request.UserId)
                throw new BadRequestException("You do not have such payment method.");

            return Mapper.Map<PaymentMethodResponseDto>(paymentMethod);
        }
    }
}
