namespace Budgetly.Application.Features.Investments.Commands.CreateInvestment
{
    public class CreateInvestmentCommandHandler : BaseHandler, IRequestHandler<CreateInvestmentCommand, InvestmentDto>
    {
        public CreateInvestmentCommandHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) { }

        public async Task<InvestmentDto> Handle(CreateInvestmentCommand request, CancellationToken cancellationToken)
        {
            var entity = Mapper.Map<Investment>(request.CreateInvestmentDto);
            entity.UserId = request.UserId;

            await Uow.Repository<Investment>().AddAsync(entity);
            await Uow.CompleteAsync();

            return Mapper.Map<InvestmentDto>(entity);
        }
    }
}
