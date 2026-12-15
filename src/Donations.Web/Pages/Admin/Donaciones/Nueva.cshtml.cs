using Donations.Web.Domain;
using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Donations.Web.Pages.Admin.Donaciones;

public sealed class NuevaDonacionModel(DonationService donations, DonorService donors) : PageModel
{
    [BindProperty]
    public DonationInput Input { get; set; } = new();

    public IReadOnlyList<SelectListItem> DonorOptions { get; private set; } = [];

    public IReadOnlyList<SelectListItem> PaymentOptions { get; } =
        Enum.GetValues<PaymentMethod>().Select(m => new SelectListItem(m.ToLabel(), m.ToString())).ToList();

    public void OnGet() => LoadDonors();

    public IActionResult OnPost()
    {
        var result = donations.Register(Input);
        if (!result.IsSuccess)
        {
            ModelState.AddFieldErrors(result.Errors);
            LoadDonors();
            return Page();
        }

        return RedirectToPage("/Admin/Donaciones/Index", new { created = true });
    }

    private void LoadDonors() =>
        DonorOptions = donors.List()
            .Select(d => new SelectListItem($"{d.FullName} ({NifMasking.Mask(d.Nif)})", d.Id.ToString()))
            .ToList();
}
