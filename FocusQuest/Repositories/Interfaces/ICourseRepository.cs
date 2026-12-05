using FocusQuest.Models;

namespace FocusQuest.Repositories.Interfaces;

public interface ICourseRepository
{
    Task<List<Course>> GetCoursesByStudentAsync(int studentId);
    Task<Course?> GetCourseWithDetailsAsync(int courseId, int studentId);
    Task<bool> CourseNameExistsAsync(int studentId, string courseName, int? excludeCourseId = null);
    Task AddCourseAsync(Course course);
    Task RemoveCourseAsync(Course course);

    Task<Topic?> GetTopicWithCourseAsync(int topicId);
    Task AddTopicAsync(Topic topic);
    Task RemoveTopicAsync(Topic topic);

    Task<List<ExamBoss>> GetExamBossesByStudentAsync(int studentId);
    Task<ExamBoss?> GetExamBossByIdAsync(int examId);
    Task<ExamBoss?> GetActiveExamBossForCourseAsync(int courseId, int studentId);
    Task AddExamBossAsync(ExamBoss boss);

    Task SaveChangesAsync();
}
