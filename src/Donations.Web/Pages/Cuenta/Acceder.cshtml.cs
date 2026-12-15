using System.Security.Claims;
using Donations.Web.Domain;
using Donations.Web.Security;
using Donations.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace Donations.Web.Pages.Cuenta;

[EnableRateLimiting(LoginRateLimit.PolicyName)]
public sealed class AccederModel(AdminCredentials credentials, LoginLockout lockout, AuditService audit) : PageModel
{
    private const string DefaultRedirect = "/admin";
    private const string ErrorKey = "Input.UserName";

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
        if (lockout.RemainingLockout() is TimeSpan remaining)
        {
            ModelState.AddModelError(ErrorKey, LockedMessage(remaining));
            return Page();
        }

        if (!credentials.Verify(Input.UserName, Input.Password))
        {
            RegisterFailure();
            return Page();
        }

        lockout.RegisterSuccess();
        var userName = Input.UserName!.Trim();
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, userName)], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        audit.Record(AuditActions.SignedIn, userName: userName);

        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : DefaultRedirect);
    }

    private void RegisterFailure()
    {
        if (lockout.RegisterFailure())
        {
            audit.Record(AuditActions.AccountLocked);
            ModelState.AddModelError(ErrorKey, LockedMessage(LoginLockout.LockoutDuration));
            return;
        }

        // Mensaje único para usuario o contraseña incorrectos (Req 6.5).
        ModelState.AddModelError(ErrorKey, "Usuario o contraseña incorrectos.");
    }

    private static string LockedMessage(TimeSpan remaining) =>
        $"La cuenta está bloqueada por demasiados intentos fallidos. Vuelva a intentarlo dentro de {Math.Max(1, (int)Math.Ceiling(remaining.TotalMinutes))} minutos.";
}
