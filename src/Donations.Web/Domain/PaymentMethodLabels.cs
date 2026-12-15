namespace Donations.Web.Domain;

public static class PaymentMethodLabels
{
    public static string ToLabel(this PaymentMethod method) => method switch
    {
        PaymentMethod.Transferencia => "Transferencia bancaria",
        PaymentMethod.Domiciliacion => "Domiciliación bancaria",
        PaymentMethod.Tarjeta => "Tarjeta",
        PaymentMethod.Bizum => "Bizum",
        PaymentMethod.Efectivo => "Efectivo",
        PaymentMethod.Cheque => "Cheque",
        _ => throw new ArgumentOutOfRangeException(nameof(method), method, null),
    };
}
