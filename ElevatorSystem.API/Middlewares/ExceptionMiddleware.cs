using ElevatorSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElevatorSystem.API.Middlewares
{
    public class ExceptionMiddleware: IMiddleware
    {
        private readonly ILoggingService _logger;
        public ExceptionMiddleware(ILoggingService logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                _logger.Log(ex.Message);

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                await context.Response.WriteAsJsonAsync(new { error = "An unexpected error occurred." });
            }
        }
    }
}
