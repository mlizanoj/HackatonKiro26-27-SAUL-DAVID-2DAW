using Donations.Web.Domain;
using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace Donations.Web.Pages.Admin.Donantes;

public sealed class DetalleDonanteModel(DonorService donors, DonationService donations, IOptions<IrpfOptions> irpfOptions) : PageModel
{
    public Donor? Donor { get; private set; }

    public IReadOnlyList<DonationListItem> Donations { get; private set; } = [];

    public IReadOnlyList<int> Years { get; private set; } = [];

    public long TotalCents { get; private set; }

    /// <summary>Estimación de la deducción por ejercicio; vacía para personas jurídicas, que tributan por el Impuesto sobre Sociedades.</summary>
    public IReadOnlyList<IrpfEstimate> IrpfEstimates { get; private set; } = [];

    public IActionResult OnGet(int id)
    {
        Donor = donors.Get(id);
        if (Donor is null)
        {
            return NotFound();
        }

        Donations = donations.ListByDonor(id);
        var totalsByYear = Donations
            .GroupBy(d => d.DonatedOn.Year)
            .ToDictionary(group => group.Key, group => group.Sum(d => d.AmountCents));

        Years = totalsByYear.Keys.OrderDescending().ToList();
        TotalCents = totalsByYear.Values.Sum();
        if (Donor.Type == DonorType.Individual)
        {
            IrpfEstimates = IrpfSimulator.EstimateByYear(totalsByYear, irpfOptions.Value);
        }

        return Page();
    }
}
