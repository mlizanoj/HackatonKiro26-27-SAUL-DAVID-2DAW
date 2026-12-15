using Donations.Web.Domain;
using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Donations.Web.Pages.Admin.Donantes;

public sealed class DonantesIndexModel(DonorService donors) : PageModel
{
    public IReadOnlyList<Donor> Donors { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public bool Created { get; set; }

    public void OnGet() => Donors = donors.List();
}
