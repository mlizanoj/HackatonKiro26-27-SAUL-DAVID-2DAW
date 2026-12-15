using Donations.Web.Domain;
using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Donations.Web.Pages.Admin;

public sealed class AuditoriaModel(AuditService audit) : PageModel
{
    public IReadOnlyList<AuditEntry> Entries { get; private set; } = [];

    public void OnGet() => Entries = audit.ListRecent();
}
