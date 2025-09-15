using Microsoft.AspNetCore.Mvc;

namespace CRMS.Controllers
{
    public class BookingsController : Controller
    {
        [HttpGet]
        public IActionResult MyBookings()
        {
            var list = new[]
            {
                new { Id=101, CarName="Toyota Corolla", StartDate=DateTime.Today, EndDate=DateTime.Today.AddDays(3), TotalDays=3, TotalAmount=6000m, Status="Pending", StatusBadgeClass="warning" }
            };
            return View(list);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var b = new { Id=id, CarName="Toyota Corolla", CarDetails="Petrol • Automatic", StartDate=DateTime.Today, EndDate=DateTime.Today.AddDays(3), TotalDays=3, TotalAmount=6000m, Status="Pending", StatusBadgeClass="warning" };
            return View(b);
        }

        [HttpPost]
        public IActionResult Create(int carId, DateTime startDate, DateTime endDate)
        {
            TempData["Success"] = "Booking submitted for approval.";
            return RedirectToAction("MyBookings");
        }
    }
}

