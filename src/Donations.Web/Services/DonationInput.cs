using Donations.Web.Domain;

namespace Donations.Web.Services;

public sealed class DonationInput
{
    public int? DonorId { get; set; }

    public string? Amount { get; set; }

    public DateOnly? DonatedOn { get; set; }

    public PaymentMethod? PaymentMethod { get; set; }
}
