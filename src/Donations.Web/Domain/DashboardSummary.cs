namespace Donations.Web.Domain;

/// <summary>Cifras del cuadro de mando de impacto (Req 11.5).</summary>
public sealed record DashboardSummary(
    int DonorCount,
    int DonationCount,
    long TotalCents,
    int CertificateCount,
    IReadOnlyList<MonthlyTotal> Months);
