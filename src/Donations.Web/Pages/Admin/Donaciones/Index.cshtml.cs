using Donations.Web.Domain;
using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Donations.Web.Pages.Admin.Donaciones;

public sealed class DonacionesIndexModel(DonationService donations) : PageModel
{
    public IReadOnlyList<DonationListItem> Donations { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public bool Created { get; set; }

    public void OnGet() => Donations = donations.List();
}
