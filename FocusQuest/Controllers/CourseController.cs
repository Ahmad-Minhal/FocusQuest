using FocusQuest.Exceptions;
using FocusQuest.Helpers;
using FocusQuest.Services.Interfaces;
using FocusQuest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers;

[Authorize(Roles = "Student")]
public class CourseController : Controller
{
    private readonly ICourseService _courseService;

    public CourseController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var studentId = User.GetUserId();
        var model = new CoursesPageViewModel
        {
            Courses = await _courseService.GetStudentCoursesAsync(studentId)
        };
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var studentId = User.GetUserId();
        var course = await _courseService.GetCourseDetailsAsync(id, studentId);
        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCourseViewModel model)
    {
        var studentId = User.GetUserId();
        try
        {
            var created = await _courseService.CreateCourseAsync(studentId, model.CourseName, model.Description);
            TempData["SuccessMessage"] = $"Course '{created.CourseName}' added successfully.";
            return RedirectToAction(nameof(Details), new { id = created.CourseId });
        }
        catch (ValidationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
        catch (RuleViolationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var studentId = User.GetUserId();
        await _courseService.DeleteCourseAsync(id, studentId);
        TempData["SuccessMessage"] = "Course removed.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddTopic(CreateTopicViewModel model)
    {
        var studentId = User.GetUserId();
        try
        {
            await _courseService.AddTopicAsync(model.CourseId, studentId, model.TopicName, model.Description);
            TempData["SuccessMessage"] = $"Topic '{model.TopicName}' added.";
        }
        catch (ValidationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = model.CourseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateExamBoss(CreateExamBossViewModel model)
    {
        var studentId = User.GetUserId();
        try
        {
            var examUtc = DateTime.SpecifyKind(model.ExamDate, DateTimeKind.Local).ToUniversalTime();
            var spawnedBoss = await _courseService.CreateExamBossAsync(model.CourseId, studentId, model.ExamTitle, examUtc);
            TempData["SuccessMessage"] = $"Exam Boss '{model.ExamTitle}' spawned with 100 HP!";
            TempData["BossSpawnedId"] = spawnedBoss.ExamId.ToString();
        }
        catch (ValidationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (RuleViolationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = model.CourseId });
    }
}
