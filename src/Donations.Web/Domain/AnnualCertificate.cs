namespace Donations.Web.Domain;

/// <summary>Certificado Anual: donaciones de un Donante en un Ejercicio y su importe total (Req 11.1).</summary>
public sealed record AnnualCertificate(
    int Year,
    PartyIdentity Donor,
    PartyIdentity Entity,
    string Purpose,
    IReadOnlyList<AnnualCertificateLine> Lines,
    long TotalCents,
    DateTime GeneratedAtUtc);
