namespace Budgetly.Application.Features.PaymentMethods.Queries.GetPaymentMethodsSummary
{
    public class GetPaymentMethodsSummaryQueryHandler : BaseHandler, IRequestHandler<GetPaymentMethodsSummaryQuery, List<PaymentMethodSummaryDto>>
    {
        public GetPaymentMethodsSummaryQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<List<PaymentMethodSummaryDto>> Handle(GetPaymentMethodsSummaryQuery request, CancellationToken cancellationToken)
        {
            var paymentMethodsSummary = await Uow.Repository<PaymentMethod>().FindAsync(u => u.UserId == request.UserId);
            
            return Mapper.Map<List<PaymentMethodSummaryDto>>(paymentMethodsSummary);
        }
    }
}
