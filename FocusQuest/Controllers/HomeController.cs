using System.Diagnostics;
using FocusQuest.Models;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? statusCode = null, string? message = null)
    {
        var code = statusCode ?? 500;
        Response.StatusCode = code;

        var model = new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            StatusCode = code,
            Message = string.IsNullOrWhiteSpace(message)
                ? "An unexpected error occurred while processing your request."
                : message
        };

        return View(model);
    }
}
