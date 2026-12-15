using Donations.Web.Demo;
using Donations.Web.Domain;
using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Donations.Web.Pages.Admin.Donantes;

public sealed class CertificadoAnualModel(CertificateService certificates, DemoMode demoMode) : PageModel
{
    public AnnualCertificate? Certificate { get; private set; }

    public string? ErrorMessage { get; private set; }

    public int DonorId { get; private set; }

    public int Year { get; private set; }

    public bool IsDemo => demoMode.IsEnabled;

    public IActionResult OnGet(int id, int year)
    {
        DonorId = id;
        Year = year;
        var result = certificates.GetAnnual(id, year);
        if (result is null)
        {
            return NotFound();
        }

        Certificate = result.Value;
        ErrorMessage = result.IsSuccess ? null : result.Errors[0].Message;
        return Page();
    }
}
