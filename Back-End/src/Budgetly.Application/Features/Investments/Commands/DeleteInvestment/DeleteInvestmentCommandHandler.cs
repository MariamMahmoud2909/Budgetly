namespace Budgetly.Application.Features.Investments.Commands.DeleteInvestment
{
    public class DeleteInvestmentCommandHandler : IRequestHandler<DeleteInvestmentCommand>
    {
        private readonly IUnitOfWork _uow;

        public DeleteInvestmentCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(DeleteInvestmentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _uow.Repository<Investment>().GetByIdAsync(request.Id);

            if (entity is null)
                throw new NotFoundException(nameof(Investment), request.Id);

            if (entity.UserId != request.UserId)
                throw new BadRequestException("You do not have access to this .");

            _uow.Repository<Investment>().Delete(entity);
            await _uow.CompleteAsync();
        }
    }
}
