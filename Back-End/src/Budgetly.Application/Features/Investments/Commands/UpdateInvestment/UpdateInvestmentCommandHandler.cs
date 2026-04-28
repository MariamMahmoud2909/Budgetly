namespace Budgetly.Application.Features.Investments.Commands.UpdateInvestment
{
    public class UpdateInvestmentCommandHandler : BaseHandler, IRequestHandler<UpdateInvestmentCommand, InvestmentDto>
    {
        public UpdateInvestmentCommandHandler(IUnitOfWork uow, IMapper mapper) : base(uow, mapper) {}

        public async Task<InvestmentDto> Handle(UpdateInvestmentCommand request, CancellationToken cancellationToken)
        {
            var entity = await Uow.Repository<Investment>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(Investment), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            Mapper.Map(request.Dto, entity);

            Uow.Repository<Investment>().Update(entity);
            await Uow.CompleteAsync();

            return Mapper.Map<InvestmentDto>(entity);
        }
    }
}
