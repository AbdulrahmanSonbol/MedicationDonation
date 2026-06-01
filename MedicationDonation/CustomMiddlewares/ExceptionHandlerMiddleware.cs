using Microsoft.AspNetCore.Mvc;
using Service.Exceptions;

namespace MedicationDonationWeb.CustomMiddlewares
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlerMiddleware> logger
            )
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
           try
           {
                await _next.Invoke(httpContext);

                await HandelNotFoundEndPointAsync(httpContext);
           }
           catch (Exception ex)
           {
                _logger.LogError(ex, "Somthing Went Wrong");

                var Problem = new ProblemDetails()
                {
                    Title = "Error while processing HTTP request",
                    Detail = ex.Message,
                    Instance = httpContext.Request.Path,
                    Status = ex switch
                    {
                        NotFoundException => StatusCodes.Status404NotFound,
                        _ => StatusCodes.Status500InternalServerError
                    }
                };

                httpContext.Response.StatusCode = Problem.Status.Value;
                await httpContext.Response.WriteAsJsonAsync(Problem);
           }
        }

        #region Helper

        private static async Task HandelNotFoundEndPointAsync(HttpContext httpContext)
        {
            if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound && !httpContext.Response.HasStarted)
            { 
                var Response = new ProblemDetails()
                {
                    Title = "Error while processing the http request - End point not found",
                    Detail = $"End point '{httpContext.Request.Path}' not found ",
                    Status = StatusCodes.Status404NotFound,
                    Instance = httpContext.Request.Path
                };

                await httpContext.Response.WriteAsJsonAsync(Response);
            }
        } 

        #endregion
    }
}
