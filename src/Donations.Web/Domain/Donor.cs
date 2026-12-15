namespace Donations.Web.Domain;

/// <summary>Donante. <see cref="Name"/> es el nombre o la razón social; <see cref="LastNames"/> solo aplica a personas físicas.</summary>
public sealed record Donor(
    int Id,
    DonorType Type,
    string Name,
    string? LastNames,
    string Nif,
    string FiscalAddress)
{
    public string FullName => string.IsNullOrWhiteSpace(LastNames) ? Name : $"{Name} {LastNames}";
}
