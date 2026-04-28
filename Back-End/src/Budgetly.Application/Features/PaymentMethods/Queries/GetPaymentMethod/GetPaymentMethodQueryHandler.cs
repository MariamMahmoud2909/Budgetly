namespace Budgetly.Application.Features.PaymentMethods.Queries.GetPaymentMethod
{
    public class GetPaymentMethodQueryHandler : BaseHandler, IRequestHandler<GetPaymentMethodQuery, PaymentMethodDto>
    {
        public GetPaymentMethodQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<PaymentMethodDto> Handle(GetPaymentMethodQuery request, CancellationToken cancellationToken)
        {
            var entity = await Uow.Repository<PaymentMethod>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(PaymentMethod), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            return Mapper.Map<PaymentMethodDto>(entity);
        }
    }
}
