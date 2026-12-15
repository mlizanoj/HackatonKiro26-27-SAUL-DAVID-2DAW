namespace Donations.Web.Data;

public sealed class SqliteException(int resultCode, string message) : Exception(message)
{
    public int ResultCode { get; } = resultCode;

    public bool IsConstraintViolation => ResultCode == SqliteNative.Constraint;
}
