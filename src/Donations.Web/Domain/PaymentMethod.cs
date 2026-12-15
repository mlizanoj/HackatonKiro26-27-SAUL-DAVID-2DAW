namespace Donations.Web.Domain;

/// <summary>Lista cerrada de Formas de pago (Req 4.4).</summary>
public enum PaymentMethod
{
    Transferencia,
    Domiciliacion,
    Tarjeta,
    Bizum,
    Efectivo,
    Cheque,
}
