using System.Globalization;
using Donations.Web.Data;
using Donations.Web.Domain;

namespace Donations.Web.Services;

/// <summary>
/// Emisión idempotente del Certificado de Donación con número correlativo (Req 5.3, 5.9, 5.10)
/// y Certificado Anual por Donante y Ejercicio (Req 11.1).
/// </summary>
public sealed class CertificateService(
    Database database,
    EntityProfileService profiles,
    DonorService donors,
    AuditService audit,
    TimeProvider timeProvider)
{
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>Devuelve el certificado existente o lo emite; devuelve null si la donación no existe.</summary>
    public Result<CertificateDocument>? IssueOrGet(int donationId)
    {
        var profileError = CheckProfile(out var profile);
        if (profileError is not null)
        {
            return Result<CertificateDocument>.Fail(string.Empty, profileError);
        }

        using var session = database.Open();
        CertificateDocument? document = null;
        var issued = false;
        session.InTransaction(() =>
        {
            issued = TryIssue(session, donationId);
            document = Load(session, donationId, profile!);
        });

        if (document is null)
        {
            return null;
        }

        if (issued)
        {
            audit.Record(AuditActions.CertificateIssued, donationId);
        }

        return Result<CertificateDocument>.Ok(document);
    }

    /// <summary>Agrupa las donaciones del donante en el año natural; devuelve null si el donante no existe.</summary>
    public Result<AnnualCertificate>? GetAnnual(int donorId, int year)
    {
        var donor = donors.Get(donorId);
        if (donor is null)
        {
            return null;
        }

        var profileError = CheckProfile(out var profile);
        if (profileError is not null)
        {
            return Result<AnnualCertificate>.Fail(string.Empty, profileError);
        }

        using var session = database.Open();
        var lines = session.Query(
            """
            SELECT DonatedOn, AmountCents, PaymentMethod FROM Donations
            WHERE DonorId = ?1 AND DonatedOn >= ?2 AND DonatedOn <= ?3
            ORDER BY DonatedOn, Id
            """,
            row => new AnnualCertificateLine(
                DateOnly.ParseExact(row.GetString(0), DateFormat, CultureInfo.InvariantCulture),
                row.GetInt64(1),
                Enum.Parse<PaymentMethod>(row.GetString(2))),
            donorId,
            $"{year:D4}-01-01",
            $"{year:D4}-12-31");

        if (lines.Count == 0)
        {
            return Result<AnnualCertificate>.Fail(string.Empty, $"El donante no tiene donaciones en el ejercicio {year}.");
        }

        return Result<AnnualCertificate>.Ok(new AnnualCertificate(
            year,
            new PartyIdentity(donor.FullName, donor.Nif, donor.FiscalAddress),
            new PartyIdentity(profile!.Name, profile.Nif, profile.Address),
            profile.Purpose,
            lines,
            lines.Sum(line => line.AmountCents),
            timeProvider.GetUtcNow().UtcDateTime));
    }

    private string? CheckProfile(out EntityProfile? profile)
    {
        profile = profiles.Get();
        if (profile is null)
        {
            return "Complete la Ficha de la Entidad antes de emitir certificados.";
        }

        return profile.Ley49Acogida
            ? null
            : "No se puede emitir el certificado: la entidad no está acogida al régimen fiscal de la Ley 49/2002.";
    }

    private bool TryIssue(SqliteSession session, int donationId) =>
        session.Execute(
            """
            INSERT INTO Certificates (DonationId, Number, IssuedAtUtc)
            SELECT d.Id, (SELECT COALESCE(MAX(Number), 0) + 1 FROM Certificates), ?2
            FROM Donations d
            WHERE d.Id = ?1 AND NOT EXISTS (SELECT 1 FROM Certificates c WHERE c.DonationId = d.Id)
            """,
            donationId,
            timeProvider.GetUtcNow().UtcDateTime.ToString("O", CultureInfo.InvariantCulture)) == 1;

    private static CertificateDocument? Load(SqliteSession session, int donationId, EntityProfile profile) =>
        session.QuerySingleOrDefault(
            """
            SELECT c.Number, c.IssuedAtUtc, TRIM(r.Name || ' ' || COALESCE(r.LastNames, '')), r.Nif, r.FiscalAddress,
                   d.AmountCents, d.DonatedOn, d.PaymentMethod
            FROM Certificates c
            JOIN Donations d ON d.Id = c.DonationId
            JOIN Donors r ON r.Id = d.DonorId
            WHERE c.DonationId = ?1
            """,
            row => new CertificateDocument(
                row.GetInt64(0),
                DateTime.Parse(row.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                new PartyIdentity(row.GetString(2), row.GetString(3), row.GetString(4)),
                new PartyIdentity(profile.Name, profile.Nif, profile.Address),
                profile.Purpose,
                row.GetInt64(5),
                DateOnly.ParseExact(row.GetString(6), DateFormat, CultureInfo.InvariantCulture),
                Enum.Parse<PaymentMethod>(row.GetString(7))),
            donationId);
}
