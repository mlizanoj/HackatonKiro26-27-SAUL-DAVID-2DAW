namespace Donations.Web.Services;

public sealed record Result<T>(T? Value, IReadOnlyList<FieldError> Errors)
{
    public bool IsSuccess => Errors.Count == 0;

    public static Result<T> Ok(T value) => new(value, []);

    public static Result<T> Fail(IReadOnlyList<FieldError> errors) => new(default, errors);

    public static Result<T> Fail(string field, string message) => Fail([new FieldError(field, message)]);
}
