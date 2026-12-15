namespace Donations.Web.Domain;

/// <summary>Acciones sensibles que se registran en auditoría (Req 6.17).</summary>
public static class AuditActions
{
    public const string ProfileSaved = "Actualización de la ficha de la entidad";
    public const string DonorRegistered = "Alta de donante";
    public const string DonationRegistered = "Registro de donación";
    public const string CertificateIssued = "Emisión de certificado";
    public const string AccountLocked = "Bloqueo de cuenta por intentos fallidos";
    public const string SignedIn = "Inicio de sesión";
}
