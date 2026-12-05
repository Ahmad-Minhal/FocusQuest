namespace FocusQuest.Exceptions;

/// <summary>
/// Raised when an operation violates a Focus Quest business rule
/// (e.g., past quest deadline, overlapping focus session, insufficient coins, duplicate quest completion).
/// </summary>
public class RuleViolationException : Exception
{
    public string RuleCode { get; }

    public RuleViolationException(string message, string ruleCode = "RULE_VIOLATION") : base(message)
    {
        RuleCode = ruleCode;
    }
}
