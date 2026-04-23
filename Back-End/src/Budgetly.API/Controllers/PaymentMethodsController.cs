using Budgetly.Application.Features.PaymentMethods.Queries.GetPaymentMethods;
using Budgetly.Application.Features.PaymentMethods.Queries.GetPaymentMethodsSummary;

namespace Budgetly.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentMethodsController : BaseController
    {
        public PaymentMethodsController(IMediator mediator) : base(mediator) { }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await Send(new GetPaymentMethodsQuery(CurrentUserId));
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await Send(new GetPaymentMethodQuery(CurrentUserId, id));
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetPaymentMethodsSummary()
        {
            var result = await Send(new GetPaymentMethodsSummaryQuery(CurrentUserId)); 
            return Ok(result);
        }
    }
}
