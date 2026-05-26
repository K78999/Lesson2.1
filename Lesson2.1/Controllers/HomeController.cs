using Lesson2._1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Lesson2._1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Message"] = "Welcome to ASP.NET MVC";
            return View();
        }

        public IActionResult About()
        {
            ViewData["StudentName"] = "Nguyễn Văn A";
            return View();
        }

        public IActionResult Contact()
        {
            ViewData["StudentEmail"] = "student@example.com";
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
    }
}
