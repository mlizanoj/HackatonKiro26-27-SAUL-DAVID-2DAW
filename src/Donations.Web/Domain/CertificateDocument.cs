namespace Donations.Web.Domain;

/// <summary>Contenido del Certificado de Donación según el artículo 24 de la Ley 49/2002 (Req 5.4 a 5.9).</summary>
public sealed record CertificateDocument(
    long Number,
    DateTime IssuedAtUtc,
    PartyIdentity Donor,
    PartyIdentity Entity,
    string Purpose,
    long AmountCents,
    DateOnly DonatedOn,
    PaymentMethod PaymentMethod);
