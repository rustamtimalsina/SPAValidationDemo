using Microsoft.AspNetCore.Mvc;
using SPAValidationDemo.Models;

namespace SPAValidationDemo.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(User model)
        {
            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            {
                ViewBag.Error = "Both Username and Password are required!";
                return View();
            }

            ViewBag.Message = "Login successful!";
            return View();
        }
    }
}
