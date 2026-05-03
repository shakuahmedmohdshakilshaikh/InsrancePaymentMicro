namespace PaymentMicroService.Api.Middelware
{
    public class RequestResponseLoggingMiddleware
    {
        RequestDelegate next;
        ILogger logger;

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
        {
            this.logger = logger;
            this.next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            //  Log Request
            logger.LogInformation($"Request: {context.Request.Method} {context.Request.Path}");

            await next(context);

            //Log Response
            logger.LogInformation($"Response Status: {context.Response.StatusCode}");
        }
    }
}
