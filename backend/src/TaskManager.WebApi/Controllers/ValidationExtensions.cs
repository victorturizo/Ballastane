using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TaskManager.WebApi.Controllers;

public static class ValidationExtensions
{
    /// <summary>Converts FluentValidation failures into a ModelState for ValidationProblem().</summary>
    public static ModelStateDictionary ToModelState(this ValidationResult result)
    {
        var modelState = new ModelStateDictionary();
        foreach (var error in result.Errors)
            modelState.AddModelError(error.PropertyName, error.ErrorMessage);
        return modelState;
    }
}
