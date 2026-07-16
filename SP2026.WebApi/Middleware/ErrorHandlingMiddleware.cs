using SP2026.Business.Exceptions;

namespace SP2026.WebApi.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch(AppException ex)
            {
                _logger.LogWarning(ex, "Handled application exception");

                context.Response.StatusCode = ex.StatusCode;
                context.Response.ContentType = "application/json";

                var errorResponse = new
                {
                    error = ex.Message
                };
                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (Exception ex)
            {
                
                _logger.LogError(ex, "An unexpected error occurred in PlateShare.");

                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";


                var errorResponse = new
                {
                    error = $"Error occured : {ex.Message}"
                };

                await context.Response.WriteAsJsonAsync(errorResponse);
            }
        }
    }
}
