using Donations.Web.Domain;

namespace Donations.Web.Services;

public sealed class DonorInput
{
    public DonorType? Type { get; set; }

    public string? Name { get; set; }

    public string? LastNames { get; set; }

    public string? Nif { get; set; }

    public string? FiscalAddress { get; set; }

    public bool AcceptPrivacy { get; set; }
}
