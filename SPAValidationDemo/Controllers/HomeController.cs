using Microsoft.AspNetCore.Mvc;

namespace SPAValidationDemo.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.ServerError = "Both fields are required.";
                ViewBag.Username = username;
                return View();
            }

            // For demo: successful login goes to Dashboard
            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
