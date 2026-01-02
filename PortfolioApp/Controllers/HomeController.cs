using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortfolioApp.Models;

namespace PortfolioApp.Controllers
{
    public class HomeController : Controller
    {
        // Home page
        public IActionResult Index()
        {
            return View();
        }

        // About Me page
        public IActionResult About()
        {
            return View();
        }

        // Request form page 
        public IActionResult RequestForm()
        {
            return View();
        }

        // Success page 
        public IActionResult Success()
        {
            return View();
        }

        // Error page 
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
