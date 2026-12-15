using System.Globalization;
using Microsoft.AspNetCore.RateLimiting;

namespace Donations.Web.Security;

/// <summary>Máximo de intentos de inicio de sesión por Dirección de origen y minuto (Req 6.15).</summary>
public static class LoginRateLimit
{
    public const string PolicyName = "login";

    public const int PermitsPerMinute = 10;

    public static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    /// <summary>Indica en texto y en la cabecera Retry-After cuándo se puede reintentar.</summary>
    public static async ValueTask WriteRejectionAsync(OnRejectedContext context, CancellationToken cancellationToken)
    {
        var seconds = (int)Window.TotalSeconds;
        var response = context.HttpContext.Response;
        response.Headers.RetryAfter = seconds.ToString(CultureInfo.InvariantCulture);
        response.ContentType = "text/plain; charset=utf-8";
        await response.WriteAsync(
            $"Demasiados intentos de inicio de sesión. Vuelva a intentarlo dentro de {seconds} segundos.",
            cancellationToken);
    }
}
