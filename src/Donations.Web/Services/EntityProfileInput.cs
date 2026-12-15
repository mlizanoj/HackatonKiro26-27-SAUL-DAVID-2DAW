namespace Donations.Web.Services;

public sealed class EntityProfileInput
{
    public string? Name { get; set; }

    public string? Nif { get; set; }

    public string? Address { get; set; }

    public string? Mission { get; set; }

    public string? ContactEmail { get; set; }

    public string? Purpose { get; set; }

    public bool Ley49Acogida { get; set; }
}
