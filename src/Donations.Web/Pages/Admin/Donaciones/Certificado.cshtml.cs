using Donations.Web.Domain;
using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Donations.Web.Pages.Admin.Donaciones;

public sealed class CertificadoModel(CertificateService certificates, IConfiguration configuration) : PageModel
{
    public CertificateDocument? Document { get; private set; }

    public string? ErrorMessage { get; private set; }

    public bool IsDemo => configuration.GetValue<bool>("Demo:Seed");

    public IActionResult OnGet(int id)
    {
        var result = certificates.IssueOrGet(id);
        if (result is null)
        {
            return NotFound();
        }

        Document = result.Value;
        ErrorMessage = result.IsSuccess ? null : result.Errors[0].Message;
        return Page();
    }
}
