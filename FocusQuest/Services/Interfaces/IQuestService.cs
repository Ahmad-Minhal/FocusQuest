using FocusQuest.Models;

namespace FocusQuest.Services.Interfaces;

public record QuestCompletionResult(
    int QuestId,
    string QuestTitle,
    string QuestType,
    int CreditedXp,
    int StudentTotalXp,
    int StudentCoins,
    BossDamageResult? BossResult);

public interface IQuestService
{
    Task<List<StudyQuest>> GetStudentQuestsAsync(int studentId);
    Task<StudyQuest> CreateQuestAsync(int studentId, int topicId, string title, string? description, string questType, DateTime deadlineUtc);
    Task<QuestCompletionResult> CompleteQuestAsync(int studentId, int questId);
    Task DeleteQuestAsync(int studentId, int questId);
}
