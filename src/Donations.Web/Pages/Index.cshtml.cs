using Donations.Web.Domain;
using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Donations.Web.Pages;

public sealed class IndexModel(EntityProfileService profiles) : PageModel
{
    public EntityProfile? Profile { get; private set; }

    public void OnGet() => Profile = profiles.Get();
}
