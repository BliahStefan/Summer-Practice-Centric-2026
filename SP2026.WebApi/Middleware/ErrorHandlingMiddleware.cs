using SP2026.Business.Exceptions;
using FluentValidation;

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
            catch (AppException ex)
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
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation failed.");

                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/json";

                var errors = ex.Errors.Select(e => e.ErrorMessage);
                var errorResponse = new { error = string.Join(" ", errors) };

                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred in PlateShare.");

                if (!context.Response.HasStarted)
                {
                    context.Response.StatusCode = 500;
                    context.Response.ContentType = "application/json";

                    var errorResponse = new { error = $"Error occured : {ex.Message}" };

                    try
                    {
                        await context.Response.WriteAsJsonAsync(errorResponse);
                    }
                    catch (InvalidOperationException)
                    {
                        // Fallback if PipeWriter doesn't support required operations
                        context.Response.ContentType = "text/plain";
                        await context.Response.WriteAsync($"Error occured : {ex.Message}");
                    }
                }
            }
        }
    }
}
