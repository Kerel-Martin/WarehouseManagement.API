using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WarehouseManagement.API.Contracts;

namespace WarehouseManagement.API.Filters;

public sealed class ValidateModelAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(
        ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors
                        .Select(e => e.ErrorMessage)
                        .ToArray());

            context.Result = new BadRequestObjectResult(
                new ApiErrorResponse(
                    "validation_error",
                    "One or more validation errors occurred.",
                    context.HttpContext.TraceIdentifier,
                    errors));
        }
    }
}