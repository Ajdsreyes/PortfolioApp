using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortfolioApp.Models;

namespace PortfolioApp.Controllers
{
    public class HomeController : Controller
    {
        // Index
        public IActionResult Index()
        {
            return View();
        }

        // About Me page action
        public IActionResult About()
        {
            ViewData["Title"] = "About Me";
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

        public IActionResult RequestForm()
        {
            // Dropdown list
            var services = new List<string> {
        "UI Designer",
        "UX Researcher",
        "Cloud Architect",
        "Front-End Developer",
        "Other"
    };
            ViewBag.ServiceOptions = services;
            return View();
        }

        [HttpPost]
        public IActionResult SubmitRequest(string name, string email, string selectedService, string message)
        {
            // For database in ever (Next activity)
            return RedirectToAction("Success");
        }
    }
}