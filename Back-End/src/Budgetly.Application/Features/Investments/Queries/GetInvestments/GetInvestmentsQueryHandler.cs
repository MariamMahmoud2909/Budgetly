namespace Budgetly.Application.Features.Investments.Queries.GetInvestments
{
    public class GetInvestmentsQueryHandler : BaseHandler, IRequestHandler<GetInvestmentsQuery, List<InvestmentDto>>
    {
        public GetInvestmentsQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<List<InvestmentDto>> Handle(GetInvestmentsQuery request, CancellationToken cancellationToken)
        {
            var entities = await Uow.Repository<Investment>().FindAsync(e => e.UserId == request.UserId);
            return Mapper.Map<List<InvestmentDto>>(entities);
        }
    }
}
