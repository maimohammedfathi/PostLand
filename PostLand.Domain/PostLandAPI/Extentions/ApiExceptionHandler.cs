using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PostLandApplication.Exceptions;

namespace PostLandAPI.Extentions
{
    /// <summary>Turns expected errors into 400 and 404 responses. Anything else stays a 500.</summary>
    public class ApiExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int? status = exception switch
            {
                ValidationException => StatusCodes.Status400BadRequest,
                NotFoundException => StatusCodes.Status404NotFound,
                _ => null
            };
            if (status is null)
                return false;

            httpContext.Response.StatusCode = status.Value;
            var detail = exception is ValidationException { Errors: var errors } && errors.Any()
                ? string.Join(" ", errors.Select(e => e.ErrorMessage))
                : exception.Message;
            var problem = new ProblemDetails
            {
                Status = status,
                Title = status == StatusCodes.Status404NotFound ? "Not found" : "Invalid request",
                Detail = detail
            };
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }
    }
}
