namespace Budgetly.Application.Features.PaymentMethods.Queries.GetPaymentMethods
{
    public class GetPaymentMethodsQueryHandler : BaseHandler, IRequestHandler<GetPaymentMethodsQuery, List<PaymentMethodDto>>
    {
        public GetPaymentMethodsQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<List<PaymentMethodDto>> Handle(GetPaymentMethodsQuery request, CancellationToken cancellationToken)
        {
            var entities = await Uow.Repository<PaymentMethod>().FindAsync(e => e.UserId == request.UserId);
            return Mapper.Map<List<PaymentMethodDto>>(entities);
        }
    }
}
