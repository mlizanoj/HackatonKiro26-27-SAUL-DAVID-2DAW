using System.Security.Claims;
using Donations.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace Donations.Web.Pages.Cuenta;

[EnableRateLimiting(LoginRateLimit.PolicyName)]
public sealed class AccederModel(AdminCredentials credentials) : PageModel
{
    private const string DefaultRedirect = "/admin/donaciones";

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public bool IsConfigured => credentials.IsConfigured;

    public bool IsGenerated => credentials.IsGenerated;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!credentials.Verify(Input.UserName, Input.Password))
        {
            // Mensaje único para usuario o contraseña incorrectos (Req 6.5).
            ModelState.AddModelError("Input.UserName", "Usuario o contraseña incorrectos.");
            return Page();
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, Input.UserName!)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : DefaultRedirect);
    }
}
