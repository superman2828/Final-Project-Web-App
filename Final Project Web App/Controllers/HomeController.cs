using Final_Project_Web_App.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Final_Project_Web_App.Controllers
{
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

<<<<<<< Updated upstream
        public IActionResult Privacy()
        {
            return View();
        }
=======
        public IActionResult Nolan() => View();
        public IActionResult Jack() => View();
        public IActionResult Xuhui() => View();
>>>>>>> Stashed changes

    }
}
