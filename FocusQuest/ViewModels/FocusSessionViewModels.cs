using FocusQuest.Models;

namespace FocusQuest.ViewModels;

public class FocusPageViewModel
{
    public FocusSession? ActiveSession { get; set; }
    public List<FocusSession> History { get; set; } = new();
    public List<StudyQuest> PendingQuests { get; set; } = new();
    public SystemRuleConfig Rules { get; set; } = new();
}
