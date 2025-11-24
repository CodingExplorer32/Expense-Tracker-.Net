
using ExpenseTracker.Domain.Constracts;
using Microsoft.AspNetCore.Diagnostics;
using System.Net;

namespace ExpenseTracker.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(exception, exception.Message);

            ErrorResponse response;

            switch (exception)
            {
                case BadHttpRequestException:
                    response = new ErrorResponse
                    {
                        Title = exception.GetType().Name,       
                        StatusCode = (int)HttpStatusCode.BadRequest, 
                        Message = exception.Message
                    };
                    break;

                default:
                    response = new ErrorResponse
                    {
                        Title = "Internal Server Error",       
                        StatusCode = (int)HttpStatusCode.InternalServerError, 
                        Message = exception.Message
                    };
                    break;
            }

            httpContext.Response.StatusCode = response.StatusCode;
            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }
    }
}
