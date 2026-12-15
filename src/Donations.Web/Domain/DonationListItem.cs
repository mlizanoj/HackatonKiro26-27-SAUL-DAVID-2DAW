namespace Donations.Web.Domain;

public sealed record DonationListItem(
    int Id,
    string DonorName,
    DateOnly DonatedOn,
    long AmountCents,
    PaymentMethod PaymentMethod,
    long? CertificateNumber);
