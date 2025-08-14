using DoctorLogin.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DoctorLogin.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IDoctorLoginService _loginService;

        public DoctorController(IDoctorLoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (_loginService.Login(email, password))
                return RedirectToAction("Dashboard");

            ViewBag.Error = "Invalid login credentials";
            return View();
        }

        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
