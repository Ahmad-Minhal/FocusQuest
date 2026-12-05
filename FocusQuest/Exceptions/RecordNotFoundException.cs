namespace FocusQuest.Exceptions;

/// <summary>
/// Raised when a requested entity or record cannot be found in the database.
/// </summary>
public class RecordNotFoundException : Exception
{
    public string EntityName { get; }
    public object? Key { get; }

    public RecordNotFoundException(string entityName, object? key = null)
        : base(key is null ? $"{entityName} was not found." : $"{entityName} (ID: {key}) was not found.")
    {
        EntityName = entityName;
        Key = key;
    }

    public RecordNotFoundException(string message) : base(message)
    {
        EntityName = "Record";
    }
}
