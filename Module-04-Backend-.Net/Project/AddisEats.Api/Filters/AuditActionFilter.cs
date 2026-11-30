using Microsoft.AspNetCore.Mvc.Filters;

namespace AddisEats.Api.Filters;

public sealed class AuditActionFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        // Do not log bound action arguments.
        // They may contain phone numbers, notes, or other personal data.
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        // Request completion is logged once by RequestTimingMiddleware.
        // Unhandled exceptions are logged by ExceptionHandlingMiddleware.
    }
}
