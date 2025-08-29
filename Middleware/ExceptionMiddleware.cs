using System.Text.Json;

namespace TelegramServer.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = new
            {
                message = exception.Message,
                statusCode = context.Response.StatusCode
            };

            switch (exception)
            {
                case UnauthorizedAccessException:
                    context.Response.StatusCode = 401;
                    response = new { message = "Unauthorized access", statusCode = 401 };
                    break;
                case ArgumentException:
                    context.Response.StatusCode = 400;
                    response = new { message = exception.Message, statusCode = 400 };
                    break;
                case KeyNotFoundException:
                    context.Response.StatusCode = 404;
                    response = new { message = "Resource not found", statusCode = 404 };
                    break;
                default:
                    context.Response.StatusCode = 500;
                    response = new { message = "An internal server error occurred", statusCode = 500 };
                    break;
            }

            var jsonResponse = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(jsonResponse);
        }
    }
}
