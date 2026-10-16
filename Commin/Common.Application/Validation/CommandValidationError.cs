namespace Common.Application.Validation
{
    public sealed record CommandValidationError(string PropertyName, string ErrorCode, string Message);
}
