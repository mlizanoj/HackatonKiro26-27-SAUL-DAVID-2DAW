namespace Donations.Web.Domain;

public sealed record AnnualCertificateLine(DateOnly DonatedOn, long AmountCents, PaymentMethod PaymentMethod);
