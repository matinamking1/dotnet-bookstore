using Common.Application.Files;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Presentation.Facade.Security;
using Shop.Query.Security;

namespace Shop.Api.Shared
{
    public sealed class ApiExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ApiExceptionHandler> _logger;
        public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) => _logger = logger;
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
        {
            var status = exception switch
            {
                FacadeAccessException access => access.IsAuthenticated ? 403 : 401,
                QueryAccessDeniedException => context.User.Identity?.IsAuthenticated == true ? 403 : 401,
                DbUpdateConcurrencyException => 409,
                DbUpdateException => 409,
                InvalidCommandException or InvalidDomainException or ArgumentException => 400,
                OperationCanceledException when context.RequestAborted.IsCancellationRequested => 499,
                UnconfiguredPaymentException => 503,
                _ => 500
            };
            if (status >= 500) _logger.LogError(exception, "API operation failed. Trace: {TraceId}", context.TraceIdentifier);
            context.Response.StatusCode = status;
            var problem = new ProblemDetails
            {
                Status = status,
                Title = status switch
                {
                    400 => "Invalid request.",
                    401 => "Authentication required.",
                    403 => "Access denied.",
                    409 => "The resource changed or conflicts with existing data.",
                    499 => "Request canceled.",
                    503 => "The required external service is not configured.",
                    _ => "An unexpected error occurred."
                }
            };
            if (exception is InvalidCommandException validation && validation.Errors.Count > 0)
                problem.Extensions["errors"] = validation.Errors.GroupBy(error => error.PropertyName)
                    .ToDictionary(group => group.Key, group => group.Select(error => error.Message).ToArray());
            problem.Extensions["traceId"] = context.TraceIdentifier;
            if (exception is FileCleanupException) problem.Extensions["dataWasSaved"] = true;
            if (status != 499) await context.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }
    }
}
