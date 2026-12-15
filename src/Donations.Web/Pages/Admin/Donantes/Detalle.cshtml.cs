using Donations.Web.Domain;
using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Donations.Web.Pages.Admin.Donantes;

public sealed class DetalleDonanteModel(DonorService donors, DonationService donations) : PageModel
{
    public Donor? Donor { get; private set; }

    public IReadOnlyList<DonationListItem> Donations { get; private set; } = [];

    public IReadOnlyList<int> Years { get; private set; } = [];

    public long TotalCents { get; private set; }

    public IActionResult OnGet(int id)
    {
        Donor = donors.Get(id);
        if (Donor is null)
        {
            return NotFound();
        }

        Donations = donations.ListByDonor(id);
        Years = Donations.Select(d => d.DonatedOn.Year).Distinct().OrderDescending().ToList();
        TotalCents = Donations.Sum(d => d.AmountCents);
        return Page();
    }
}
