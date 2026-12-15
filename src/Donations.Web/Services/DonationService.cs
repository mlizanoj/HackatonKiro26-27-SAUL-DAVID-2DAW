using System.Globalization;
using Donations.Web.Data;
using Donations.Web.Domain;

namespace Donations.Web.Services;

/// <summary>
/// Registro de Donaciones en dinero por el Administrador (Req 4.2 a 4.4, 4.8, 4.11),
/// histórico por Donante (Req 11.4) y cuadro de mando (Req 11.5).
/// </summary>
public sealed class DonationService(Database database, TimeProvider timeProvider, AuditService audit)
{
    private const string DateFormat = "yyyy-MM-dd";
    private const int DashboardMonths = 12;

    private const string SelectListItems = """
        SELECT d.Id, TRIM(r.Name || ' ' || COALESCE(r.LastNames, '')), d.DonatedOn, d.AmountCents, d.PaymentMethod, c.Number
        FROM Donations d
        JOIN Donors r ON r.Id = d.DonorId
        LEFT JOIN Certificates c ON c.DonationId = d.Id
        """;

    private const string OrderByDateDescending = " ORDER BY d.DonatedOn DESC, d.Id DESC";

    public IReadOnlyList<DonationListItem> List()
    {
        using var session = database.Open();
        return session.Query(SelectListItems + OrderByDateDescending, MapListItem);
    }

    public IReadOnlyList<DonationListItem> ListByDonor(int donorId)
    {
        using var session = database.Open();
        return session.Query(SelectListItems + " WHERE d.DonorId = ?1" + OrderByDateDescending, MapListItem, donorId);
    }

    public DashboardSummary GetSummary()
    {
        using var session = database.Open();
        var totals = session.Query(
            """
            SELECT (SELECT COUNT(*) FROM Donors), COUNT(*), COALESCE(SUM(AmountCents), 0), (SELECT COUNT(*) FROM Certificates)
            FROM Donations
            """,
            row => (Donors: row.GetInt32(0), Donations: row.GetInt32(1), Cents: row.GetInt64(2), Certificates: row.GetInt32(3)))[0];

        var months = session.Query(
            """
            SELECT CAST(substr(DonatedOn, 1, 4) AS INTEGER), CAST(substr(DonatedOn, 6, 2) AS INTEGER), SUM(AmountCents), COUNT(*)
            FROM Donations
            GROUP BY substr(DonatedOn, 1, 7)
            ORDER BY substr(DonatedOn, 1, 7) DESC
            LIMIT ?1
            """,
            row => new MonthlyTotal(row.GetInt32(0), row.GetInt32(1), row.GetInt64(2), row.GetInt32(3)),
            DashboardMonths);

        return new DashboardSummary(totals.Donors, totals.Donations, totals.Cents, totals.Certificates, months);
    }

    public Result<int> Register(DonationInput input)
    {
        var errors = Validate(input, out var cents);
        if (errors.Count > 0)
        {
            return Result<int>.Fail(errors);
        }

        using var session = database.Open();
        var donorExists = session.Query("SELECT 1 FROM Donors WHERE Id = ?1", _ => true, input.DonorId!.Value).Count > 0;
        if (!donorExists)
        {
            return Result<int>.Fail(nameof(input.DonorId), "Elija un donante de la lista.");
        }

        var id = session.Insert(
            "INSERT INTO Donations (DonorId, AmountCents, DonatedOn, PaymentMethod) VALUES (?1, ?2, ?3, ?4)",
            input.DonorId.Value,
            cents,
            input.DonatedOn!.Value.ToString(DateFormat, CultureInfo.InvariantCulture),
            input.PaymentMethod!.Value.ToString());

        audit.Record(AuditActions.DonationRegistered, checked((int)id));
        return Result<int>.Ok(checked((int)id));
    }

    private static DonationListItem MapListItem(SqliteRow row) => new(
        row.GetInt32(0),
        row.GetString(1),
        DateOnly.ParseExact(row.GetString(2), DateFormat, CultureInfo.InvariantCulture),
        row.GetInt64(3),
        Enum.Parse<PaymentMethod>(row.GetString(4)),
        row.GetNullableInt64(5));

    private List<FieldError> Validate(DonationInput input, out long cents)
    {
        var errors = new List<FieldError>();
        if (input.DonorId is null)
        {
            errors.Add(new FieldError(nameof(input.DonorId), "Elija un donante de la lista."));
        }

        if (!Money.TryParse(input.Amount, out cents))
        {
            errors.Add(new FieldError(nameof(input.Amount), "Indique un importe mayor que 0 y hasta 1.000.000 €, con dos decimales como máximo."));
        }

        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        if (input.DonatedOn is null || input.DonatedOn > today)
        {
            errors.Add(new FieldError(nameof(input.DonatedOn), "Indique la fecha de la donación; no puede ser posterior a hoy."));
        }

        if (input.PaymentMethod is null || !Enum.IsDefined(input.PaymentMethod.Value))
        {
            errors.Add(new FieldError(nameof(input.PaymentMethod), "Elija una forma de pago de la lista."));
        }

        return errors;
    }
}
