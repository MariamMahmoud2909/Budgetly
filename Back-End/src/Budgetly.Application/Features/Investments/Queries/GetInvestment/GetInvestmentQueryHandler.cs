namespace Budgetly.Application.Features.Investments.Queries.GetInvestment
{
    public class GetInvestmentQueryHandler : BaseHandler, IRequestHandler<GetInvestmentQuery, InvestmentDto>
    {
        public GetInvestmentQueryHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<InvestmentDto> Handle(GetInvestmentQuery request, CancellationToken cancellationToken)
        {
            var entity = await Uow.Repository<Investment>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(Investment), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            return Mapper.Map<InvestmentDto>(entity);
        }
    }
}
