namespace Donations.Web.Domain;

/// <summary>
/// Tramos y porcentajes de la deducción por donativos en el IRPF. Se configuran en la sección
/// "Irpf" de appsettings.json porque cambian con la normativa (Req 12.1).
/// </summary>
public sealed class IrpfOptions
{
    public const string SectionName = "Irpf";

    public long FirstTrancheCents { get; set; } = 25_000;

    public int FirstTrancheRate { get; set; } = 80;

    public int RemainderRate { get; set; } = 40;

    public int RecurrentRemainderRate { get; set; } = 45;
}
