using System.Globalization;
using Donations.Web.Data;
using Donations.Web.Domain;

namespace Donations.Web.Services;

/// <summary>Emisión idempotente del Certificado de Donación con número correlativo (Req 5.3, 5.9, 5.10).</summary>
public sealed class CertificateService(Database database, EntityProfileService profiles, TimeProvider timeProvider)
{
    /// <summary>Devuelve el certificado existente o lo emite; devuelve null si la donación no existe.</summary>
    public Result<CertificateDocument>? IssueOrGet(int donationId)
    {
        var profile = profiles.Get();
        if (profile is null)
        {
            return Result<CertificateDocument>.Fail(string.Empty, "Complete la Ficha de la Entidad antes de emitir certificados.");
        }

        if (!profile.Ley49Acogida)
        {
            return Result<CertificateDocument>.Fail(
                string.Empty,
                "No se puede emitir el certificado: la entidad no está acogida al régimen fiscal de la Ley 49/2002.");
        }

        using var session = database.Open();
        CertificateDocument? document = null;
        session.InTransaction(() =>
        {
            EnsureIssued(session, donationId);
            document = Load(session, donationId, profile);
        });

        return document is null ? null : Result<CertificateDocument>.Ok(document);
    }

    private void EnsureIssued(SqliteSession session, int donationId)
    {
        session.Execute(
            """
            INSERT INTO Certificates (DonationId, Number, IssuedAtUtc)
            SELECT d.Id, (SELECT COALESCE(MAX(Number), 0) + 1 FROM Certificates), ?2
            FROM Donations d
            WHERE d.Id = ?1 AND NOT EXISTS (SELECT 1 FROM Certificates c WHERE c.DonationId = d.Id)
            """,
            donationId,
            timeProvider.GetUtcNow().UtcDateTime.ToString("O", CultureInfo.InvariantCulture));
    }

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
                DateOnly.ParseExact(row.GetString(6), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                Enum.Parse<PaymentMethod>(row.GetString(7))),
            donationId);
}
