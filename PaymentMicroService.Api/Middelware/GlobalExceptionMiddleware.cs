using System.Text.Json;
using PaymentMicroService.Application.DTO;
using SendGrid.Helpers.Errors.Model;

namespace PaymentMicroService.Api.Middelware
{
    public class GlobalExceptionMiddleware
    {
        RequestDelegate next;
        ILogger<GlobalExceptionMiddleware> logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            this.logger = logger;
            this.next = next;

        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Global Exception Occured");

                context.Response.ContentType = "application/json";

                int statusCode;
                string message;

                switch (ex)
                {
                    case BadRequestException:
                        statusCode = StatusCodes.Status400BadRequest;
                        message = ex.Message;
                        break;

                    case UnauthorizedException:
                        statusCode = StatusCodes.Status401Unauthorized;
                        message = ex.Message;
                        break;

                    case NotFoundException:
                        statusCode = StatusCodes.Status404NotFound;
                        message = ex.Message;
                        break;

                    default:
                        statusCode = StatusCodes.Status500InternalServerError;
                        message = ex.Message;
                        break;
                }

                context.Response.StatusCode = statusCode;

                var response = ApiResponse<string>.ErrorResponse(message);

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response)
                );
            }

        }
    }
}
