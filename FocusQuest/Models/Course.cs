using System.ComponentModel.DataAnnotations;

namespace FocusQuest.Models;

public class Course
{
    [Key]
    public int CourseId { get; set; }

    public int UserId { get; set; }
    public Student? Student { get; set; }

    [Required, StringLength(120)]
    public string CourseName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<Topic> Topics { get; set; } = new();
    public List<ExamBoss> ExamBosses { get; set; } = new();
}

public class Topic
{
    [Key]
    public int TopicId { get; set; }

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    [Required, StringLength(120)]
    public string TopicName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public List<StudyQuest> Quests { get; set; } = new();
}
