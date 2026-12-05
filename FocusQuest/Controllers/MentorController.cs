using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers;

[Authorize(Roles = "Mentor")]
public class MentorController : Controller
{
    public IActionResult Dashboard()
    {
        return View();
    }
}
