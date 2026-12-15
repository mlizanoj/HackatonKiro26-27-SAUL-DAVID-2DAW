namespace Donations.Web.Domain;

/// <summary>Total recaudado en un mes para el cuadro de mando (Req 11.5).</summary>
public sealed record MonthlyTotal(int Year, int Month, long TotalCents, int DonationCount);
