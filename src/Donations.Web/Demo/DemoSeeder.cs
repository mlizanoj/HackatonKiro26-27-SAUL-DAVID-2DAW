using Donations.Web.Domain;
using Donations.Web.Services;

namespace Donations.Web.Demo;

/// <summary>
/// Carga datos 100 % ficticios cuando la base de datos está vacía (Req 10.5, 10.6).
/// Los NIF tienen carácter de control válido, pero no corresponden a personas ni entidades reales.
/// </summary>
public sealed class DemoSeeder(EntityProfileService profiles, DonorService donors, DonationService donations, TimeProvider timeProvider)
{
    private const string FictitiousAddress = "Calle Ficticia 1, 50001 Ciudad Demo";

    public void SeedIfEmpty()
    {
        if (profiles.Get() is not null)
        {
            return;
        }

        Ensure(profiles.Save(new EntityProfileInput
        {
            Name = "Asociación Horizonte Solidario (ficticia)",
            Nif = "G12345674",
            Address = "Avenida Inventada 10, 50002 Ciudad Demo",
            Mission = "Apoyo escolar y alimentario a familias en situación de vulnerabilidad.",
            ContactEmail = "contacto@horizonte-solidario.example",
            Purpose = "Programa de becas comedor y refuerzo escolar.",
            Ley49Acogida = true,
        }));

        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        var lucia = AddDonor(DonorType.Individual, "Lucía", "Ejemplo Prueba", "12345678Z");
        var martin = AddDonor(DonorType.Individual, "Martín", "Ficticio Demo", "X1234567L");
        var company = AddDonor(DonorType.Juridico, "Comercial Inventada Demo S.L.", null, "B76543214");

        AddDonation(lucia, "120,00", today.AddYears(-1), PaymentMethod.Transferencia);
        AddDonation(lucia, "50,00", today.AddDays(-40), PaymentMethod.Bizum);
        AddDonation(lucia, "25,00", today.AddDays(-10), PaymentMethod.Domiciliacion);
        AddDonation(martin, "150,00", today.AddDays(-5), PaymentMethod.Transferencia);
        AddDonation(company, "1.200,00", today.AddDays(-2), PaymentMethod.Transferencia);
        AddDonation(martin, "30,00", today.AddDays(-20), PaymentMethod.Efectivo);
        AddDonation(martin, "100,00", today.AddDays(-15), PaymentMethod.Tarjeta);

        // Donaciones crecientes en los dos ejercicios anteriores: Martín es donante recurrente (Req 12.2).
        AddDonation(martin, "40,00", today.AddYears(-2), PaymentMethod.Domiciliacion);
        AddDonation(martin, "60,00", today.AddYears(-1), PaymentMethod.Domiciliacion);
    }

    private int AddDonor(DonorType type, string name, string? lastNames, string nif) =>
        Ensure(donors.Create(new DonorInput
        {
            Type = type,
            Name = name,
            LastNames = lastNames,
            Nif = nif,
            FiscalAddress = FictitiousAddress,
            AcceptPrivacy = true,
        })).Id;

    private void AddDonation(int donorId, string amount, DateOnly date, PaymentMethod method) =>
        Ensure(donations.Register(new DonationInput { DonorId = donorId, Amount = amount, DonatedOn = date, PaymentMethod = method }));

    private static T Ensure<T>(Result<T> result) =>
        result.IsSuccess
            ? result.Value!
            : throw new InvalidOperationException($"Datos de demostración no válidos: {result.Errors[0].Message}");
}
