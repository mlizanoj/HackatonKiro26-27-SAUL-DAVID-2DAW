namespace Donations.Web.Security;

/// <summary>
/// Bloquea la cuenta de administración durante 15 minutos tras 5 intentos fallidos consecutivos (Req 6.4).
/// El estado vive en memoria: el prototipo tiene una sola cuenta y un solo proceso.
/// </summary>
public sealed class LoginLockout(TimeProvider timeProvider)
{
    public const int MaxFailedAttempts = 5;

    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private readonly Lock _sync = new();
    private int _failedAttempts;
    private DateTimeOffset? _lockedUntil;

    /// <summary>Tiempo que falta para el desbloqueo, o null si la cuenta no está bloqueada.</summary>
    public TimeSpan? RemainingLockout()
    {
        lock (_sync)
        {
            var remaining = _lockedUntil - timeProvider.GetUtcNow();
            return remaining > TimeSpan.Zero ? remaining : null;
        }
    }

    /// <summary>Anota un intento fallido y devuelve true si con él la cuenta queda bloqueada.</summary>
    public bool RegisterFailure()
    {
        lock (_sync)
        {
            _failedAttempts++;
            if (_failedAttempts < MaxFailedAttempts)
            {
                return false;
            }

            _failedAttempts = 0;
            _lockedUntil = timeProvider.GetUtcNow().Add(LockoutDuration);
            return true;
        }
    }

    public void RegisterSuccess()
    {
        lock (_sync)
        {
            _failedAttempts = 0;
            _lockedUntil = null;
        }
    }
}
