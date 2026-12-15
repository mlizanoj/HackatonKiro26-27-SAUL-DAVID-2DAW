using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Donations.Web.Pages;

public static class ModelStateExtensions
{
    /// <summary>Vuelca los errores del servicio en los campos del formulario con el prefijo indicado.</summary>
    public static void AddFieldErrors(this ModelStateDictionary modelState, IEnumerable<FieldError> errors, string prefix = "Input")
    {
        foreach (var error in errors)
        {
            var key = string.IsNullOrEmpty(error.Field) ? string.Empty : $"{prefix}.{error.Field}";
            modelState.AddModelError(key, error.Message);
        }
    }
}
