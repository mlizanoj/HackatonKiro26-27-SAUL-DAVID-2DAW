using System.Globalization;
using System.Text.RegularExpressions;

namespace Donations.Web.Domain;

/// <summary>Importes en céntimos enteros, sin coma flotante (Req 4.2).</summary>
public static partial class Money
{
    public const long MaxCents = 100_000_000;

    private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-ES");

    /// <summary>Acepta "12,50", "12.50" o "1.234,50". Rechaza importes no positivos, más de dos decimales y más de 1.000.000 €.</summary>
    public static bool TryParse(string? input, out long cents)
    {
        cents = 0;
        var text = (input ?? string.Empty).Trim();
        if (text.Contains(','))
        {
            text = text.Replace(".", string.Empty).Replace(',', '.');
        }

        var match = AmountPattern().Match(text);
        if (!match.Success)
        {
            return false;
        }

        var euros = long.Parse(match.Groups["euros"].Value, CultureInfo.InvariantCulture);
        var decimals = match.Groups["cents"].Value.PadRight(2, '0');
        var value = (euros * 100) + long.Parse(decimals, CultureInfo.InvariantCulture);
        if (value is <= 0 or > MaxCents)
        {
            return false;
        }

        cents = value;
        return true;
    }

    /// <summary>1234,5 € en céntimos (123450) se muestra como "1.234,50".</summary>
    public static string Format(long cents) => (cents / 100m).ToString("N2", Spanish);

    [GeneratedRegex(@"^(?<euros>[0-9]{1,7})(\.(?<cents>[0-9]{1,2}))?$")]
    private static partial Regex AmountPattern();
}
