using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Common.Application.Validation
{
    public class CommandValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;
        public CommandValidationBehavior(IEnumerable<IValidator<TRequest>> validators) => _validators = validators;

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var errors = new List<ValidationFailure>();
            // Scoped validators may share a context; run sequentially.
            foreach (var validator in _validators)
            {
                var result = await validator.ValidateAsync(request, cancellationToken);
                errors.AddRange(result.Errors);
            }
            if (errors.Count > 0)
                throw new InvalidCommandException(string.Join(Environment.NewLine, errors.Select(x => x.ErrorMessage)),
                    null, errors.Select(x => new CommandValidationError(x.PropertyName, x.ErrorCode, x.ErrorMessage)));
            cancellationToken.ThrowIfCancellationRequested();
            return await next(cancellationToken);
        }
    }
}
