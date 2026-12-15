using System.Globalization;
using Donations.Web.Data;
using Donations.Web.Domain;

namespace Donations.Web.Services;

/// <summary>
/// Registro de auditoría (Req 6.17). Solo guarda acción, fecha, usuario e identificador del registro,
/// nunca NIF, contraseñas ni otros datos personales (Req 6.18).
/// </summary>
public sealed class AuditService(Database database, TimeProvider timeProvider, IHttpContextAccessor httpContextAccessor)
{
    public const string SystemUser = "sistema";

    private const int ListLimit = 200;

    public void Record(string action, int? recordId = null, string? userName = null)
    {
        var actor = userName ?? httpContextAccessor.HttpContext?.User.Identity?.Name ?? SystemUser;
        using var session = database.Open();
        session.Execute(
            "INSERT INTO AuditEntries (OccurredAtUtc, UserName, Action, RecordId) VALUES (?1, ?2, ?3, ?4)",
            timeProvider.GetUtcNow().UtcDateTime.ToString("O", CultureInfo.InvariantCulture),
            actor,
            action,
            recordId);
    }

    public IReadOnlyList<AuditEntry> ListRecent()
    {
        using var session = database.Open();
        return session.Query(
            "SELECT OccurredAtUtc, UserName, Action, RecordId FROM AuditEntries ORDER BY Id DESC LIMIT ?1",
            row => new AuditEntry(
                DateTime.Parse(row.GetString(0), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                row.GetString(1),
                row.GetString(2),
                row.IsNull(3) ? null : row.GetInt32(3)),
            ListLimit);
    }
}
