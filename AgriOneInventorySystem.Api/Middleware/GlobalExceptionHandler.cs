using AgriOneInventorySystem.Application.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AgriOneInventorySystem.Api.Middleware
{
    internal sealed class GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError(exception, "Unhandled exception occured");

            //INHERITS FROM EXCEPTION SO HINDI GAGANA YUNG MESSAGE SA THROW NEW SA SERVICE LAYER
            //httpContext.Response.StatusCode = exception switch
            //{
            //    ApplicationException => StatusCodes.Status400BadRequest,
            //    _ => StatusCodes.Status500InternalServerError
            //};

            var (statusCode, title) = exception switch
            {
                BadRequestException => (StatusCodes.Status400BadRequest, "Bad Reqest"),
                NotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
                _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
            };

            httpContext.Response.StatusCode = statusCode;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Type = exception.GetType().Name,
                    Title = "An error occureds",
                    Detail = exception.Message
                }
            });


        }
    }
}
