namespace LibraryManagement.Exceptions
{
    /// <summary>
    /// Exception that aggregates multiple validation errors.
    /// </summary>
    public class ValidationException : Exception
    {
        public List<ValidationError> Errors { get; }

        public ValidationException(string message, List<ValidationError> errors)
            : base(message)
        {
            Errors = errors;
        }

        public ValidationException(List<ValidationError> errors)
            : base("One or more validation errors occurred.")
        {
            Errors = errors;
        }

        public ValidationException(string fieldName, string message)
            : base(message)
        {
            Errors = new List<ValidationError>
            {
                new ValidationError(fieldName, message)
            };
        }
    }

    public class ValidationError
    {
        public string FieldName { get; }
        public string Message { get; }

        public ValidationError(string fieldName, string message)
        {
            FieldName = fieldName;
            Message = message;
        }

        public override string ToString() => $"{FieldName}: {Message}";
    }
}
