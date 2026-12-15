namespace Donations.Web.Domain;

/// <summary>Estimación orientativa de la deducción en la cuota del IRPF de un Donante Individual (Req 12.1 a 12.3).</summary>
public static class IrpfSimulator
{
    /// <summary>
    /// Donante recurrente en <paramref name="year"/>: tiene donaciones en ese año y en los dos anteriores, y el importe
    /// de cada uno de los dos últimos años es igual o superior al del año inmediatamente anterior (Req 12.2).
    /// </summary>
    public static bool IsRecurrent(IReadOnlyDictionary<int, long> totalsByYear, int year)
    {
        if (!totalsByYear.TryGetValue(year, out var current)
            || !totalsByYear.TryGetValue(year - 1, out var previous)
            || !totalsByYear.TryGetValue(year - 2, out var beforePrevious))
        {
            return false;
        }

        return beforePrevious > 0 && previous >= beforePrevious && current >= previous;
    }

    /// <summary>Aplica el porcentaje del primer tramo y, al resto, el general o el de donante recurrente (Req 12.1, 12.3).</summary>
    public static long Deduction(long donatedCents, bool isRecurrent, IrpfOptions options)
    {
        if (donatedCents <= 0)
        {
            return 0;
        }

        var firstTranche = Math.Min(donatedCents, options.FirstTrancheCents);
        var remainder = donatedCents - firstTranche;
        var remainderRate = isRecurrent ? options.RecurrentRemainderRate : options.RemainderRate;
        return Percentage(firstTranche, options.FirstTrancheRate) + Percentage(remainder, remainderRate);
    }

    public static IReadOnlyList<IrpfEstimate> EstimateByYear(IReadOnlyDictionary<int, long> totalsByYear, IrpfOptions options) =>
        totalsByYear.Keys
            .OrderDescending()
            .Select(year =>
            {
                var recurrent = IsRecurrent(totalsByYear, year);
                return new IrpfEstimate(year, totalsByYear[year], recurrent, Deduction(totalsByYear[year], recurrent, options));
            })
            .ToList();

    /// <summary>Porcentaje en céntimos, redondeado al céntimo más próximo.</summary>
    private static long Percentage(long cents, int rate) => ((cents * rate) + 50) / 100;
}
