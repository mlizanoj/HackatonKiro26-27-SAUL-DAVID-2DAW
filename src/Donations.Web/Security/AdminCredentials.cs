using System.Security.Cryptography;
using System.Text;

namespace Donations.Web.Security;

/// <summary>
/// Credenciales del Administrador. Se leen de las variables de entorno DONATIONS_ADMIN_USER y
/// DONATIONS_ADMIN_PASSWORD o, en modo demostración, se generan al azar; nunca salen del código
/// ni de ficheros versionados (Req 6.14, 10.5).
/// </summary>
public sealed class AdminCredentials
{
    public const string DefaultDemoUser = "admin";

    private const string PasswordAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
    private const int GeneratedPasswordLength = 20;

    private readonly string? _user;
    private readonly string? _password;

    private AdminCredentials(string? user, string? password, bool isGenerated)
    {
        _user = user;
        _password = password;
        IsGenerated = isGenerated;
    }

    public bool IsConfigured => !string.IsNullOrEmpty(_user) && !string.IsNullOrEmpty(_password);

    public bool IsGenerated { get; }

    public static AdminCredentials FromConfiguration(IConfiguration configuration)
    {
        var user = configuration["DONATIONS_ADMIN_USER"];
        var password = configuration["DONATIONS_ADMIN_PASSWORD"];
        if (!string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(password))
        {
            return new AdminCredentials(user, password, isGenerated: false);
        }

        return configuration.GetValue<bool>("Demo:Seed")
            ? new AdminCredentials(DefaultDemoUser, RandomNumberGenerator.GetString(PasswordAlphabet, GeneratedPasswordLength), isGenerated: true)
            : new AdminCredentials(null, null, isGenerated: false);
    }

    /// <summary>Muestra una sola vez, en la consola y no en los registros, las credenciales generadas.</summary>
    public void PrintGeneratedCredentials(TextWriter output)
    {
        if (!IsGenerated)
        {
            return;
        }

        output.WriteLine();
        output.WriteLine("=== Credenciales de demostración (se muestran una sola vez) ===");
        output.WriteLine($"Usuario:    {_user}");
        output.WriteLine($"Contraseña: {_password}");
        output.WriteLine("Para fijarlas, defina DONATIONS_ADMIN_USER y DONATIONS_ADMIN_PASSWORD antes de arrancar.");
        output.WriteLine();
    }

    public bool Verify(string? user, string? password) =>
        IsConfigured
        & FixedTimeEquals(user?.Trim(), _user)
        & FixedTimeEquals(password, _password);

    private static bool FixedTimeEquals(string? candidate, string? expected) =>
        CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(candidate ?? string.Empty)),
            SHA256.HashData(Encoding.UTF8.GetBytes(expected ?? string.Empty)));
}
