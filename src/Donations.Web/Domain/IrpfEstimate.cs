namespace Donations.Web.Domain;

public sealed record IrpfEstimate(int Year, long DonatedCents, bool IsRecurrent, long DeductionCents);
