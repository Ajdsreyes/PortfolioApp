using Microsoft.AspNetCore.Mvc;

public class ProjectsController : Controller
{
    // Project page
    public IActionResult Index()
    {
        return View();
    }
}