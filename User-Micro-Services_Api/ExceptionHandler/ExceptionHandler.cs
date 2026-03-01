using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Users_Servives_Infrastracture.Exceptions;


namespace Users_Micro_Services.ExceptionHandler
{
    public class ExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ExceptionHandler> _logger;

        public ExceptionHandler(ILogger<ExceptionHandler> logger)
        {
                _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {

            var code= exception switch
            {
               KeyNotFoundException => StatusCodes.Status404NotFound,
                ArgumentException => StatusCodes.Status400BadRequest,
                UserNotFoundException=> StatusCodes.Status404NotFound,                
                _ => StatusCodes.Status500InternalServerError
            };
            var problemDetails = new ProblemDetails
            {
                Title = "An error occurred while processing your request.",
                Status = code,
                Detail = exception.Message
            };

            //logging 
            _logger.LogError(exception, exception.Message);

            httpContext.Response.StatusCode = problemDetails.Status??StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/json";
           
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return false;
        }
    }
}
