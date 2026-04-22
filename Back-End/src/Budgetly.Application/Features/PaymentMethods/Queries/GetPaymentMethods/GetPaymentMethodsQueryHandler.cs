namespace Budgetly.Application.Features.PaymentMethods.Queries.GetPaymentMethods
{
    public class GetPaymentMethodsQueryHandler: BaseHandler, IRequestHandler<GetPaymentMethodsQuery, List<PaymentMethodResponseDto>>
    {
        public GetPaymentMethodsQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<List<PaymentMethodResponseDto>> Handle(GetPaymentMethodsQuery request, CancellationToken cancellationToken)
        {
            var paymentMethods = await Uow.Repository<PaymentMethod>().FindAsync(u => u.UserId == request.UserId);
            
            return Mapper.Map<List<PaymentMethodResponseDto>>(paymentMethods);
        }
    }
}
