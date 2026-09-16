using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Warehouse.Domain.Common;

namespace WarehouseManagement.API.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IStringLocalizer<SharedResources> localizer)
    {
        _next = next;
        _logger = logger;
        _localizer = localizer;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unhandled request failure");

            await WriteErrorResponseAsync(context, ex);
        }
    }

    private async Task WriteErrorResponseAsync(
        HttpContext context,
        Exception exception)
    {
        var statusCode = StatusCodes.Status500InternalServerError;
        var code = "internal_server_error";
        var message = "An unexpected error occurred.";
        IDictionary<string, string[]>? errors = null;

        switch (exception)
        {
            case ValidationException validationException:
                statusCode = StatusCodes.Status400BadRequest;
                code = "validation_error";
                message = _localizer["ValidationError"];

                errors = validationException.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group
                            .Select(error =>
                                error.ErrorCode == "ExpiryDateFuture"
                                    ? _localizer["ExpiryDateFuture"].Value
                                    : error.ErrorMessage)
                            .ToArray());

                break;

            case NotFoundException:
                statusCode = StatusCodes.Status404NotFound;
                code = "not_found";
                message = exception.Message;
                break;

            case BusinessRuleException businessRuleException:
                statusCode = StatusCodes.Status409Conflict;
                code = businessRuleException.Code;
                message = businessRuleException.Message;
                break;
        }

        var response = new
        {
            code,
            message,
            traceId = context.TraceIdentifier,
            errors
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(response);
    }
}