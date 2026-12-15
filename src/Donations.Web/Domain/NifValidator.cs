using System.Text.RegularExpressions;

namespace Donations.Web.Domain;

/// <summary>Validación formal de DNI, NIE y CIF con su carácter de control (Req 1.2, 2.3, 2.4).</summary>
public static partial class NifValidator
{
    private const string DniLetters = "TRWAGMYFPDXBNJZSQVHLCKE";
    private const string CifControlLetters = "JABCDEFGHI";
    private const string CifLetterControlOnly = "PQRSNW";
    private const string CifDigitControlOnly = "ABEH";

    public static string Normalize(string? raw) =>
        (raw ?? string.Empty).Replace(" ", string.Empty).Replace("-", string.Empty).Trim().ToUpperInvariant();

    public static NifKind Classify(string? raw)
    {
        var nif = Normalize(raw);
        if (DniPattern().IsMatch(nif))
        {
            return HasValidDniLetter(nif[..8], nif[8]) ? NifKind.Dni : NifKind.Invalid;
        }

        if (NiePattern().IsMatch(nif))
        {
            var digits = "XYZ".IndexOf(nif[0]) + nif[1..8];
            return HasValidDniLetter(digits, nif[8]) ? NifKind.Nie : NifKind.Invalid;
        }

        if (CifPattern().IsMatch(nif))
        {
            return HasValidCifControl(nif) ? NifKind.Cif : NifKind.Invalid;
        }

        return NifKind.Invalid;
    }

    public static bool IsValid(string? raw) => Classify(raw) != NifKind.Invalid;

    private static bool HasValidDniLetter(string digits, char letter) =>
        DniLetters[(int)(long.Parse(digits) % 23)] == letter;

    private static bool HasValidCifControl(string cif)
    {
        var sum = 0;
        for (var i = 0; i < 7; i++)
        {
            var digit = cif[i + 1] - '0';
            sum += i % 2 == 0 ? (digit * 2 / 10) + (digit * 2 % 10) : digit;
        }

        var controlDigit = (10 - (sum % 10)) % 10;
        var control = cif[8];
        var digitMatches = control == (char)('0' + controlDigit);
        var letterMatches = control == CifControlLetters[controlDigit];

        if (CifLetterControlOnly.Contains(cif[0]))
        {
            return letterMatches;
        }

        return CifDigitControlOnly.Contains(cif[0]) ? digitMatches : digitMatches || letterMatches;
    }

    [GeneratedRegex("^[0-9]{8}[A-Z]$")]
    private static partial Regex DniPattern();

    [GeneratedRegex("^[XYZ][0-9]{7}[A-Z]$")]
    private static partial Regex NiePattern();

    [GeneratedRegex("^[ABCDEFGHJNPQRSUVW][0-9]{7}[0-9A-J]$")]
    private static partial Regex CifPattern();
}
