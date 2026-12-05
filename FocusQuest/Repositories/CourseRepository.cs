using FocusQuest.Data;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FocusQuest.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly AppDbContext _db;

    public CourseRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Course>> GetCoursesByStudentAsync(int studentId) =>
        _db.Courses
            .Where(c => c.UserId == studentId)
            .Include(c => c.Topics)
                .ThenInclude(t => t.Quests)
            .Include(c => c.ExamBosses)
            .OrderByDescending(c => c.CreatedAtUtc)
            .ToListAsync();

    public Task<Course?> GetCourseWithDetailsAsync(int courseId, int studentId) =>
        _db.Courses
            .Where(c => c.CourseId == courseId && c.UserId == studentId)
            .Include(c => c.Topics)
                .ThenInclude(t => t.Quests)
            .Include(c => c.ExamBosses)
            .FirstOrDefaultAsync();

    public Task<bool> CourseNameExistsAsync(int studentId, string courseName, int? excludeCourseId = null)
    {
        var normalized = courseName.Trim().ToLower();
        return _db.Courses.AnyAsync(c =>
            c.UserId == studentId &&
            c.CourseName.ToLower() == normalized &&
            (!excludeCourseId.HasValue || c.CourseId != excludeCourseId.Value));
    }

    public async Task AddCourseAsync(Course course) => await _db.Courses.AddAsync(course);

    public Task RemoveCourseAsync(Course course)
    {
        _db.Courses.Remove(course);
        return Task.CompletedTask;
    }

    public Task<Topic?> GetTopicWithCourseAsync(int topicId) =>
        _db.Topics
            .Include(t => t.Course)
            .Include(t => t.Quests)
            .FirstOrDefaultAsync(t => t.TopicId == topicId);

    public async Task AddTopicAsync(Topic topic) => await _db.Topics.AddAsync(topic);

    public Task RemoveTopicAsync(Topic topic)
    {
        _db.Topics.Remove(topic);
        return Task.CompletedTask;
    }

    public Task<List<ExamBoss>> GetExamBossesByStudentAsync(int studentId) =>
        _db.Exams
            .Where(e => e.UserId == studentId)
            .Include(e => e.Course)
            .OrderBy(e => e.ExamDateUtc)
            .ToListAsync();

    public Task<ExamBoss?> GetExamBossByIdAsync(int examId) =>
        _db.Exams
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.ExamId == examId);

    public Task<ExamBoss?> GetActiveExamBossForCourseAsync(int courseId, int studentId) =>
        _db.Exams
            .Where(e => e.CourseId == courseId && e.UserId == studentId && e.BossHealth > 0)
            .OrderBy(e => e.ExamDateUtc)
            .FirstOrDefaultAsync();

    public async Task AddExamBossAsync(ExamBoss boss) => await _db.Exams.AddAsync(boss);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
