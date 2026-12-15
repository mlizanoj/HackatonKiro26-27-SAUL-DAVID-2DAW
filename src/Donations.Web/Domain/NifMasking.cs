namespace Donations.Web.Domain;

/// <summary>Muestra solo los cuatro últimos caracteres del NIF en los listados (Req 7.9).</summary>
public static class NifMasking
{
    private const int VisibleCharacters = 4;

    public static string Mask(string nif) =>
        nif.Length <= VisibleCharacters
            ? nif
            : new string('*', nif.Length - VisibleCharacters) + nif[^VisibleCharacters..];
}
