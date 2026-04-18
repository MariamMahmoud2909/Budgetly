using ValidationException = Budgetly.Application.Common.Exceptions.ValidationException;

namespace Budgetly.Application.Common.Behaviors
{
    // IPipelineBehavior<TRequest, TResponse> is MediatR's middleware interface, TRequest is the Command type
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        // MediatR injects ALL validators registered for this request type
        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators) => _validators = validators;

        public async Task<TResponse> Handle( TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next(); // no validators = skip validation

            var context = new ValidationContext<TRequest>(request);

            // Run all validators and collect every failure
            var failures = _validators.Select(v => v.Validate(context)).SelectMany(result => result.Errors)
                .Where(error => error != null).ToList();

            if (failures.Any())
            {
                var errors = string.Join(", ", failures.Select(f => f.ErrorMessage));
                throw new ValidationException(errors);
            }

            // No failures — call the actual handler
            return await next();
        }
    }
}
