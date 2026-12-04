using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AlincaSoftApi.Common;

public class ValidateModelFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var failures = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(kv => kv.Value!.Errors.Select(e => new ValidationFailure(kv.Key,
                    string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Sorğu düzgün deyil." : e.ErrorMessage)))
                .ToList();

            throw new ValidationException("Validation error", failures);
        }
    }
}
