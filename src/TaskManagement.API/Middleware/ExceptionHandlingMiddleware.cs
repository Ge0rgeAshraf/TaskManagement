using System.Net;
using System.Text.Json;
using FluentValidation;
using TaskManagement.Application.Common;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.API.Middleware;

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
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, response) = exception switch
        {
            NotFoundException notFoundEx => (
                (int)HttpStatusCode.NotFound,
                ApiResponse<object>.FailureResponse(notFoundEx.Message)
            ),
            BadRequestException badRequestEx => (
                (int)HttpStatusCode.BadRequest,
                ApiResponse<object>.FailureResponse(badRequestEx.Message)
            ),
            ForbiddenException forbiddenEx => (
                (int)HttpStatusCode.Forbidden,
                ApiResponse<object>.FailureResponse(forbiddenEx.Message)
            ),
            ValidationException validationEx => (
                (int)HttpStatusCode.BadRequest,
                ApiResponse<object>.FailureResponse(
                    "One or more validation errors occurred.",
                    validationEx.Errors.Select(e => e.ErrorMessage).ToList()
                )
            ),
            _ => (
                (int)HttpStatusCode.InternalServerError,
                ApiResponse<object>.FailureResponse("An internal server error occurred.")
            )
        };

        context.Response.StatusCode = statusCode;

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}
