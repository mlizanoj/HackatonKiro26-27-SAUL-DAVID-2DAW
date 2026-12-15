using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Donations.Web.Pages.Admin;

public sealed class FichaModel(EntityProfileService profiles) : PageModel
{
    [BindProperty]
    public EntityProfileInput Input { get; set; } = new();

    public bool Saved { get; private set; }

    public void OnGet()
    {
        var profile = profiles.Get();
        if (profile is null)
        {
            return;
        }

        Input = new EntityProfileInput
        {
            Name = profile.Name,
            Nif = profile.Nif,
            Address = profile.Address,
            Mission = profile.Mission,
            ContactEmail = profile.ContactEmail,
            Purpose = profile.Purpose,
            Ley49Acogida = profile.Ley49Acogida,
        };
    }

    public void OnPost()
    {
        var result = profiles.Save(Input);
        ModelState.AddFieldErrors(result.Errors);
        Saved = result.IsSuccess;
    }
}
