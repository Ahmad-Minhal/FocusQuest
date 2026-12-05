using FocusQuest.Exceptions;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;

namespace FocusQuest.Services;

/// <summary>
/// Manages student courses, study topics, and linked Exam Bosses.
/// Enforces BR-03 (unique course names per student) and ownership checks.
/// </summary>
public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public Task<List<Course>> GetStudentCoursesAsync(int studentId) =>
        _courseRepository.GetCoursesByStudentAsync(studentId);

    public async Task<Course> GetCourseDetailsAsync(int courseId, int studentId)
    {
        var course = await _courseRepository.GetCourseWithDetailsAsync(courseId, studentId);
        if (course is null)
            throw new RecordNotFoundException("Course", courseId);

        return course;
    }

    public async Task<Course> CreateCourseAsync(int studentId, string courseName, string? description)
    {
        if (string.IsNullOrWhiteSpace(courseName))
            throw new ValidationException("Course name is required.", nameof(courseName));

        var trimmedName = courseName.Trim();
        if (trimmedName.Length > 120)
            throw new ValidationException("Course name cannot exceed 120 characters.", nameof(courseName));

        if (await _courseRepository.CourseNameExistsAsync(studentId, trimmedName))
            throw new RuleViolationException(
                $"You already have a course named '{trimmedName}'. Course names must be unique per student.",
                "DUPLICATE_COURSE_NAME");

        var course = new Course
        {
            UserId = studentId,
            CourseName = trimmedName,
            Description = description?.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _courseRepository.AddCourseAsync(course);
        await _courseRepository.SaveChangesAsync();
        return course;
    }

    public async Task DeleteCourseAsync(int courseId, int studentId)
    {
        var course = await _courseRepository.GetCourseWithDetailsAsync(courseId, studentId);
        if (course is null)
            throw new RecordNotFoundException("Course", courseId);

        await _courseRepository.RemoveCourseAsync(course);
        await _courseRepository.SaveChangesAsync();
    }

    public async Task<Topic> AddTopicAsync(int courseId, int studentId, string topicName, string? description)
    {
        if (string.IsNullOrWhiteSpace(topicName))
            throw new ValidationException("Topic name is required.", nameof(topicName));

        var course = await _courseRepository.GetCourseWithDetailsAsync(courseId, studentId);
        if (course is null)
            throw new RecordNotFoundException("Course", courseId);

        var topic = new Topic
        {
            CourseId = course.CourseId,
            TopicName = topicName.Trim(),
            Description = description?.Trim()
        };

        await _courseRepository.AddTopicAsync(topic);
        await _courseRepository.SaveChangesAsync();
        return topic;
    }

    public async Task DeleteTopicAsync(int topicId, int studentId)
    {
        var topic = await _courseRepository.GetTopicWithCourseAsync(topicId);
        if (topic is null || topic.Course is null || topic.Course.UserId != studentId)
            throw new RecordNotFoundException("Topic", topicId);

        await _courseRepository.RemoveTopicAsync(topic);
        await _courseRepository.SaveChangesAsync();
    }

    public async Task<ExamBoss> CreateExamBossAsync(int courseId, int studentId, string examTitle, DateTime examDateUtc)
    {
        if (string.IsNullOrWhiteSpace(examTitle))
            throw new ValidationException("Exam title is required.", nameof(examTitle));

        if (examDateUtc <= DateTime.UtcNow)
            throw new RuleViolationException(
                "Exam date must be in the future.",
                "PAST_EXAM_DATE");

        var course = await _courseRepository.GetCourseWithDetailsAsync(courseId, studentId);
        if (course is null)
            throw new RecordNotFoundException("Course", courseId);

        var boss = new ExamBoss
        {
            UserId = studentId,
            CourseId = course.CourseId,
            ExamTitle = examTitle.Trim(),
            ExamDateUtc = examDateUtc,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _courseRepository.AddExamBossAsync(boss);
        await _courseRepository.SaveChangesAsync();
        return boss;
    }

    public Task<List<ExamBoss>> GetStudentExamBossesAsync(int studentId) =>
        _courseRepository.GetExamBossesByStudentAsync(studentId);
}
