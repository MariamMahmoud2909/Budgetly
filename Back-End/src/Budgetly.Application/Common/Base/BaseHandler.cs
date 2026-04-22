namespace Budgetly.Application.Common.Base
{
    public abstract class BaseHandler
    {
        protected readonly IUnitOfWork Uow;
        protected readonly IMapper Mapper;

        protected BaseHandler(IUnitOfWork uow, IMapper mapper)
        {
            Uow = uow;
            Mapper = mapper;
        }
    }
}
