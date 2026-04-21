namespace Budgetly.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        private readonly IMediator _mediator;

        protected BaseController(IMediator mediator) => _mediator = mediator;

        protected string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        protected Task<TResponse> Send<TResponse>(IRequest<TResponse> request) => _mediator.Send(request);

        protected Task Send(IRequest request) => _mediator.Send(request);
    }
}
