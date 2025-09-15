using Microsoft.AspNetCore.Mvc;
using CRMS.Controllers.Filters;

namespace CRMS.Controllers
{
    [RequireRole("Admin")]
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            ViewBag.TotalCars = 42;
            ViewBag.AvailableCars = 30;
            ViewBag.TotalBookings = 128;
            ViewBag.TotalDrivers = 5;
            ViewBag.AvailableDrivers = 3;
            ViewBag.NotAvailableDrivers = 2;
            return View();
        }
    }
}

