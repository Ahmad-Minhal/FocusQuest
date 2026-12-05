using FocusQuest.Models;

namespace FocusQuest.Services.Interfaces;

public interface ICourseService
{
    Task<List<Course>> GetStudentCoursesAsync(int studentId);
    Task<Course> GetCourseDetailsAsync(int courseId, int studentId);
    Task<Course> CreateCourseAsync(int studentId, string courseName, string? description);
    Task DeleteCourseAsync(int courseId, int studentId);

    Task<Topic> AddTopicAsync(int courseId, int studentId, string topicName, string? description);
    Task DeleteTopicAsync(int topicId, int studentId);

    Task<ExamBoss> CreateExamBossAsync(int courseId, int studentId, string examTitle, DateTime examDateUtc);
    Task<List<ExamBoss>> GetStudentExamBossesAsync(int studentId);
}
