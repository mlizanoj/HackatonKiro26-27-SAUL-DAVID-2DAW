namespace Donations.Web.Demo;

/// <summary>Modo demostración: carga datos ficticios y añade la leyenda al certificado (Req 5.11, 10.5).</summary>
public sealed class DemoMode(IConfiguration configuration)
{
    public bool IsEnabled { get; } = configuration.GetValue<bool>("Demo:Seed");
}
