using CRMS.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CRMS.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login() => View(new LoginViewModel());

        [HttpPost]
        public IActionResult Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);
            // Demo role routing
            var role = model.Email.Contains("admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Customer";
            HttpContext.Session.SetString("Role", role);
            HttpContext.Session.SetString("UserName", model.Email);
            TempData["Success"] = $"Logged in as {role} (demo).";
            if (!string.IsNullOrEmpty(returnUrl)) return Redirect(returnUrl);
            return role == "Admin"
                ? RedirectToAction("Dashboard", "Admin")
                : RedirectToAction("Dashboard", "Customer");
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            TempData["Success"] = "Registered (demo).";
            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "Logged out (demo).";
            return RedirectToAction("Index", "Home");
        }
    }
}

