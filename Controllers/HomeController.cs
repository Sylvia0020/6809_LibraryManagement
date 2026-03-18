using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;
using LibraryManagement.Models;

namespace LibraryManagement.Controllers
{
    public class HomeController : Controller
    {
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
            var exceptionHandlerPathFeature =
                HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            string exceptionMessage = "";

            if (exceptionHandlerPathFeature?.Error is FileNotFoundException)
            {
                exceptionMessage = "The file was not found.";
            }
            else if (exceptionHandlerPathFeature?.Error is UnauthorizedAccessException)
            {
                exceptionMessage = "Access denied.";
            }
            else
            {
                exceptionMessage = "Something went wrong.";
            }

            if (exceptionHandlerPathFeature?.Path == "/")
            {
                exceptionMessage += " Page: Home.";
            }

            ViewBag.ExceptionMessage = exceptionMessage;

            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
