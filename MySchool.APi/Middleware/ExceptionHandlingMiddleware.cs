using FluentValidation;
using MySchool.Application.Common.Exceptions;
using MySchool.Shared.Wrappers;
using System.Text.Json;

namespace MySchool.APi.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var correlationId = (Guid)(context.Items["CorrelationId"] ?? Guid.Empty);

            var response = new Response<object>
            {
                CorrelationId = correlationId,
                Timestamp = DateTime.UtcNow,
                Succeeded = false
            };

            switch (exception)
            {
                case ValidationException valEx:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    response.Code = BusinessCode.ValidationError;
                    foreach (var error in valEx.Errors)
                    {
                        response.Errors.Add(error.ErrorMessage);
                    }
                    break;

                case NotFoundException nfEx:
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    response.Code = BusinessCode.NotFound;
                    response.Errors.Add(nfEx.Message);
                    break;

                case ConflictException cEx:
                    context.Response.StatusCode = StatusCodes.Status409Conflict;
                    response.Code = BusinessCode.Conflict;
                    response.Errors.Add(cEx.Message);
                    break;

                case UnauthorizedException uaEx:
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    response.Code = BusinessCode.Unauthorized;
                    response.Errors.Add(uaEx.Message);
                    break;

                case ForbiddenException fEx:
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    response.Code = BusinessCode.Forbidden;
                    response.Errors.Add(fEx.Message);
                    break;

                default:
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    response.Code = BusinessCode.InternalError;
                    response.Errors.Add("An unexpected error occurred: " + exception.Message);
                    break;
            }

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var result = JsonSerializer.Serialize(response, options);
            await context.Response.WriteAsync(result);
        }
    }

    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
