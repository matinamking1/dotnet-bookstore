namespace Common.Application.Validation
{
    public class InvalidCommandException : Exception
    {
        public string? Details { get; }
        public IReadOnlyList<CommandValidationError> Errors { get; }
        public InvalidCommandException() : this("ورودی فرمان نامعتبر است") { }
        public InvalidCommandException(string message) : this(message, null) { }
        public InvalidCommandException(string message, string? details)
            : this(message, details, Array.Empty<CommandValidationError>()) { }
        public InvalidCommandException(string message, string? details, IEnumerable<CommandValidationError> errors)
            : base(message)
        {
            Details = details;
            Errors = Array.AsReadOnly(errors.ToArray());
        }
    }

}
