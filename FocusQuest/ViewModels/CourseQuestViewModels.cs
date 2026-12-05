using System.ComponentModel.DataAnnotations;
using FocusQuest.Models;

namespace FocusQuest.ViewModels;

public class CoursesPageViewModel
{
    public List<Course> Courses { get; set; } = new();
    public CreateCourseViewModel NewCourse { get; set; } = new();
}

public class CreateCourseViewModel
{
    [Required(ErrorMessage = "Course name is required.")]
    [StringLength(120)]
    public string CourseName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}

public class CreateTopicViewModel
{
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Topic name is required.")]
    [StringLength(120)]
    public string TopicName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}

public class CreateExamBossViewModel
{
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Exam title is required.")]
    [StringLength(150)]
    public string ExamTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Exam date is required.")]
    public DateTime ExamDate { get; set; } = DateTime.UtcNow.AddDays(14);
}

public class CreateQuestViewModel
{
    public int TopicId { get; set; }
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Quest title is required.")]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(600)]
    public string? Description { get; set; }

    [Required]
    public string QuestType { get; set; } = "Reading";

    [Required(ErrorMessage = "Please enter a valid quest deadline.")]
    public DateTime Deadline { get; set; } = DateTime.UtcNow.AddDays(3);
}
