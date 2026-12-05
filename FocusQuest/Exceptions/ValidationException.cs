namespace FocusQuest.Exceptions;

/// <summary>
/// Raised when user input fails validation rules (e.g., empty course name, weak password, invalid duration).
/// </summary>
public class ValidationException : Exception
{
    public string? FieldName { get; }

    public ValidationException(string message, string? fieldName = null) : base(message)
    {
        FieldName = fieldName;
    }
}
