namespace Donations.Web.Domain;

/// <summary>Entrada del Registro de auditoría. No guarda NIF, contraseñas ni otros datos personales (Req 6.18).</summary>
public sealed record AuditEntry(DateTime OccurredAtUtc, string UserName, string Action, int? RecordId);
