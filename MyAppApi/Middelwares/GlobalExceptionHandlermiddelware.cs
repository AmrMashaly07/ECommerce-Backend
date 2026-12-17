using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace MyAppApi.Middelwares
{
    public class GlobalExceptionHandlermiddelware 
    {
        private readonly ILogger<GlobalExceptionHandlermiddelware> logger;
        private readonly RequestDelegate next;
        public GlobalExceptionHandlermiddelware(ILogger<GlobalExceptionHandlermiddelware> logger, RequestDelegate next)
        {
            this.logger = logger;
            this.next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                ProblemDetails problem = new ProblemDetails
                {
                    Status = (int)HttpStatusCode.InternalServerError,
                    Type = "Server Error",
                    Title = "An unexpected error occurred!",
                    Detail = "An Intenal Server Error occurred! Please try again later or contact support."
                };
                string JsonResponse = JsonSerializer.Serialize(problem);
                await context.Response.WriteAsync(JsonResponse);
                context.Response.ContentType = "application/json";
            }
        }
    }
}
