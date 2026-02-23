using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebDevelopment.Models;

namespace WebDevelopment.Controllers;

public class DetectiveController : Controller
{
    private readonly ILogger<DetectiveController> _logger;

    public DetectiveController(ILogger<DetectiveController> logger)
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
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    // ----------- FORM GET -----------
    public IActionResult Form()
    {
        return View();
    }

// ----------- FORM POST -----------
    [HttpPost]
    public IActionResult Form(DetectiveModel user)
    {
        return View("Dashboard", user);
    }
    
    public IActionResult Dashboard()
    {
        ViewBag.TotalCases = 24;
        ViewBag.SolvedCases = 18;
        ViewBag.PendingCases = 6;
        ViewBag.ActiveAgents = 5;

        return View();
    }
}