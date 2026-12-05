using FocusQuest.Models;

namespace FocusQuest.Services.Interfaces;

public interface IBadgeService
{
    Task<List<Badge>> EvaluateAndAwardBadgesAsync(Student student);
    Task<List<Badge>> GetAllBadgesAsync();
    Task<List<UserBadge>> GetStudentBadgesAsync(int studentId);
}
