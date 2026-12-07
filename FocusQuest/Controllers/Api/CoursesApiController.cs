using FocusQuest.Helpers;
using FocusQuest.Models.Api;
using FocusQuest.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers.Api;

/// <summary>
/// Student course management REST API endpoints enforcing unique course names (BR-03).
/// </summary>
[ApiController]
[Route("api/courses")]
[Authorize(Roles = "Student")]
[Produces("application/json")]
public class CoursesApiController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesApiController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    /// <summary>
    /// Lists all courses belonging to the authenticated student.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<CourseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CourseDto>>> GetCourses()
    {
        var courses = await _courseService.GetStudentCoursesAsync(User.GetUserId());
        var result = courses.Select(c => new CourseDto(
            c.CourseId,
            c.CourseName,
            c.Description,
            c.Topics.Count,
            c.ExamBosses.Count(b => !b.IsDefeated),
            c.CreatedAtUtc)).ToList();

        return Ok(result);
    }

    /// <summary>
    /// Gets detailed information for a specific course owned by the student.
    /// </summary>
    [HttpGet("{courseId:int}")]
    [ProducesResponseType(typeof(CourseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseDto>> GetCourseById(int courseId)
    {
        var course = await _courseService.GetCourseDetailsAsync(courseId, User.GetUserId());
        return Ok(new CourseDto(
            course.CourseId,
            course.CourseName,
            course.Description,
            course.Topics.Count,
            course.ExamBosses.Count(b => !b.IsDefeated),
            course.CreatedAtUtc));
    }

    /// <summary>
    /// Creates a new course for the authenticated student.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CourseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CourseDto>> CreateCourse([FromBody] CreateCourseRequest request)
    {
        var course = await _courseService.CreateCourseAsync(
            User.GetUserId(),
            request.CourseName,
            request.Description);

        var dto = new CourseDto(
            course.CourseId,
            course.CourseName,
            course.Description,
            0,
            0,
            course.CreatedAtUtc);

        return CreatedAtAction(nameof(GetCourseById), new { courseId = course.CourseId }, dto);
    }
}
