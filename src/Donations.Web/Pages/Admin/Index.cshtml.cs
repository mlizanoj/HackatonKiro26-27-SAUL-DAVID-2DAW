using System.Globalization;
using Donations.Web.Domain;
using Donations.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Donations.Web.Pages.Admin;

public sealed class PanelModel(DonationService donations) : PageModel
{
    private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-ES");

    public DashboardSummary Summary { get; private set; } = new(0, 0, 0, 0, []);

    public static string MonthLabel(MonthlyTotal month) =>
        new DateOnly(month.Year, month.Month, 1).ToString("MMMM 'de' yyyy", Spanish);

    public void OnGet() => Summary = donations.GetSummary();
}
