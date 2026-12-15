using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Donations.Web.Pages.Admin.Donantes;

public sealed class NuevoDonanteModel(DonorService donors) : PageModel
{
    [BindProperty]
    public DonorInput Input { get; set; } = new();

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        var result = donors.Create(Input);
        if (!result.IsSuccess)
        {
            ModelState.AddFieldErrors(result.Errors);
            return Page();
        }

        return RedirectToPage("/Admin/Donantes/Index", new { created = true });
    }
}
